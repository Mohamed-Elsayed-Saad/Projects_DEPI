using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AidAmena.DAL.Entities;

namespace AidAmena.PL.Services;

public sealed class StripeCheckoutService(IHttpClientFactory clients, IConfiguration configuration, IWebHostEnvironment environment)
{
    private const string ConfigPath = "Payments:Stripe";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(configuration[$"{ConfigPath}:SecretKey"]) &&
        !string.IsNullOrWhiteSpace(configuration[$"{ConfigPath}:WebhookSecret"]) &&
        TryGetPublicBaseUri(out _);

    public async Task<(bool Success, string? CheckoutUrl, string? SessionId, string? PaymentIntentId, string? Error)> CreateCheckoutAsync(
        Payment payment, ServiceRequest request, User customer, string attemptKey, CancellationToken cancellationToken)
    {
        var secretKey = configuration[$"{ConfigPath}:SecretKey"];
        var publicBaseUrl = configuration[$"{ConfigPath}:PublicBaseUrl"]?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(secretKey) || !TryGetPublicBaseUri(out _))
            return (false, null, null, null, "Stripe needs a server Secret Key, webhook signing secret, and an HTTPS base URL (localhost is allowed only in Development). Configure them through User Secrets or the deployment secret store.");

        var amountMinor = decimal.ToInt64(decimal.Round(payment.Amount * 100m, 0, MidpointRounding.AwayFromZero));
        if (amountMinor <= 0)
            return (false, null, null, null, "The payment amount must be greater than zero.");

        var values = new Dictionary<string, string>
        {
            ["mode"] = "payment",
            ["locale"] = "auto",
            ["allowed_payment_method_types[0]"] = "card",
            ["success_url"] = $"{publicBaseUrl}/Customer/Payment?id={request.Id}&session_id={{CHECKOUT_SESSION_ID}}",
            ["cancel_url"] = $"{publicBaseUrl}/Customer/Payment?id={request.Id}&payment=cancelled",
            ["client_reference_id"] = payment.ID.ToString(CultureInfo.InvariantCulture),
            ["customer_email"] = customer.Email,
            ["line_items[0][price_data][currency]"] = "egp",
            ["line_items[0][price_data][unit_amount]"] = amountMinor.ToString(CultureInfo.InvariantCulture),
            ["line_items[0][price_data][product_data][name]"] = request.SubCategory?.Name ?? $"Aid Amena request #{request.Id}",
            ["line_items[0][price_data][product_data][description]"] = request.Description.Length <= 500 ? request.Description : request.Description[..500],
            ["line_items[0][quantity]"] = "1",
            ["metadata[paymentId]"] = payment.ID.ToString(CultureInfo.InvariantCulture),
            ["metadata[serviceRequestId]"] = request.Id.ToString(CultureInfo.InvariantCulture)
        };

        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "https://api.stripe.com/v1/checkout/sessions")
            {
                Content = new FormUrlEncodedContent(values)
            };
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);
            var attemptHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(attemptKey)));
            var canonicalParameters = string.Join("\n", values
                .OrderBy(item => item.Key, StringComparer.Ordinal)
                .Select(item => $"{item.Key.Length}:{item.Key}{item.Value.Length}:{item.Value}"));
            var parametersHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalParameters)));
            message.Headers.TryAddWithoutValidation("Idempotency-Key", $"aid-amena-payment-{payment.ID}-{attemptHash}-{parametersHash}");
            using var response = await clients.CreateClient("Stripe").SendAsync(message, cancellationToken);
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var providerMessage = json.RootElement.TryGetProperty("error", out var error) && error.TryGetProperty("message", out var text)
                    ? text.GetString()
                    : null;
                return (false, null, null, null, string.IsNullOrWhiteSpace(providerMessage)
                    ? $"Stripe could not create Checkout (HTTP {(int)response.StatusCode}). Check the Stripe account and payment settings."
                    : $"Stripe could not create Checkout: {providerMessage}");
            }

            var root = json.RootElement;
            var sessionId = root.TryGetProperty("id", out var id) ? id.GetString() : null;
            var url = root.TryGetProperty("url", out var checkoutUrl) ? checkoutUrl.GetString() : null;
            var paymentIntent = root.TryGetProperty("payment_intent", out var intent) && intent.ValueKind == JsonValueKind.String
                ? intent.GetString()
                : null;
            if (string.IsNullOrWhiteSpace(sessionId) || !Uri.TryCreate(url, UriKind.Absolute, out var checkoutUri) ||
                checkoutUri.Scheme != Uri.UriSchemeHttps || !checkoutUri.Host.Equals("checkout.stripe.com", StringComparison.OrdinalIgnoreCase))
                return (false, null, null, null, "Stripe returned an invalid Checkout URL. No payment was started.");

            return (true, checkoutUri.ToString(), sessionId, paymentIntent, null);
        }
        catch (HttpRequestException)
        {
            return (false, null, null, null, "Stripe could not be reached. Check the network and retry.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (false, null, null, null, "Stripe Checkout timed out. Retry in a moment.");
        }
        catch (JsonException)
        {
            return (false, null, null, null, "Stripe returned an unreadable Checkout response. No payment was started.");
        }
    }

    public async Task<(bool Success, bool Expired, string? CheckoutUrl, string? Error)> ResumeCheckoutAsync(string sessionId, CancellationToken cancellationToken)
    {
        var secretKey = configuration[$"{ConfigPath}:SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey)) return (false, false, null, "Stripe is not configured.");
        try
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"https://api.stripe.com/v1/checkout/sessions/{Uri.EscapeDataString(sessionId)}");
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);
            using var response = await clients.CreateClient("Stripe").SendAsync(message, cancellationToken);
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var json = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (!response.IsSuccessStatusCode)
                return (false, false, null, "Stripe could not check the existing Checkout session. Retry in a moment.");

            var root = json.RootElement;
            var status = root.TryGetProperty("status", out var statusElement) ? statusElement.GetString() : null;
            if (status == "expired") return (true, true, null, null);
            if (status == "open" && root.TryGetProperty("url", out var urlElement) &&
                Uri.TryCreate(urlElement.GetString(), UriKind.Absolute, out var checkoutUri) &&
                checkoutUri.Scheme == Uri.UriSchemeHttps && checkoutUri.Host.Equals("checkout.stripe.com", StringComparison.OrdinalIgnoreCase))
                return (true, false, checkoutUri.ToString(), null);

            return (false, false, null, "This Checkout session has finished and Stripe is confirming its payment. Refresh the page in a moment before trying again.");
        }
        catch (HttpRequestException)
        {
            return (false, false, null, "Stripe could not be reached. Check the network and retry.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (false, false, null, "Stripe Checkout timed out. Retry in a moment.");
        }
        catch (JsonException)
        {
            return (false, false, null, "Stripe returned an unreadable Checkout response.");
        }
    }

    public bool VerifyWebhookSignature(string payload, string? signatureHeader)
    {
        var secret = configuration[$"{ConfigPath}:WebhookSecret"];
        if (string.IsNullOrWhiteSpace(secret) || string.IsNullOrWhiteSpace(signatureHeader)) return false;

        long timestamp = 0;
        var signatures = new List<string>();
        foreach (var part in signatureHeader.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var separator = part.IndexOf('=');
            if (separator <= 0) continue;
            var key = part[..separator];
            var value = part[(separator + 1)..];
            if (key == "t") long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out timestamp);
            else if (key == "v1") signatures.Add(value);
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (timestamp < now - 300 || timestamp > now + 300 || signatures.Count == 0) return false;
        var signedPayload = Encoding.UTF8.GetBytes($"{timestamp}.{payload}");
        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signedPayload);
        foreach (var candidate in signatures)
        {
            try
            {
                var actual = Convert.FromHexString(candidate);
                if (actual.Length == expected.Length && CryptographicOperations.FixedTimeEquals(actual, expected)) return true;
            }
            catch (FormatException) { }
        }
        return false;
    }

    private bool TryGetPublicBaseUri(out Uri? publicUri)
    {
        publicUri = null;
        if (!Uri.TryCreate(configuration[$"{ConfigPath}:PublicBaseUrl"], UriKind.Absolute, out var uri)) return false;
        if (uri.Scheme == Uri.UriSchemeHttps ||
            (environment.IsDevelopment() && uri.IsLoopback && uri.Scheme is "http" or "https"))
        {
            publicUri = uri;
            return true;
        }
        return false;
    }
}
