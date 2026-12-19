using System.Globalization;
using System.Data;
using System.Text.Json;
using AidAmena.DAL.Database;
using AidAmena.DAL.Entities;
using AidAmena.DAL.Enum;
using AidAmena.PL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AidAmena.PL.Controllers;

[ApiController]
public sealed class StripeWebhookController(AidAmenaDbContext context, StripeCheckoutService stripe) : ControllerBase
{
    [HttpPost("/api/payments/stripe/webhook")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Receive(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(cancellationToken);
        if (!stripe.VerifyWebhookSignature(payload, Request.Headers["Stripe-Signature"].FirstOrDefault()))
            return Unauthorized();

        try
        {
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;
            var eventType = root.GetProperty("type").GetString();
            var session = root.GetProperty("data").GetProperty("object");
            if (eventType is not ("checkout.session.completed" or "checkout.session.async_payment_succeeded" or
                "checkout.session.async_payment_failed" or "checkout.session.expired"))
                return Ok(new { received = true });

            var sessionId = session.TryGetProperty("id", out var id) ? id.GetString() : null;
            var paymentIntentId = session.TryGetProperty("payment_intent", out var paymentIntent) && paymentIntent.ValueKind == JsonValueKind.String
                ? paymentIntent.GetString()
                : null;
            var paymentIdText = session.TryGetProperty("metadata", out var metadata) && metadata.TryGetProperty("paymentId", out var metadataId)
                ? metadataId.GetString()
                : null;
            if (string.IsNullOrWhiteSpace(sessionId) || !int.TryParse(paymentIdText, NumberStyles.None, CultureInfo.InvariantCulture, out var paymentId))
                return BadRequest();

            await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            var payment = await context.Payments.Include(item => item.ServiceRequest).ThenInclude(item => item.Artisan)
                .FirstOrDefaultAsync(item => item.ID == paymentId && item.PaymentMethod == PaymentMethod.Online &&
                    item.MerchantReference == sessionId, cancellationToken);
            if (payment is null) return NotFound();

            var currency = session.TryGetProperty("currency", out var currencyElement) ? currencyElement.GetString() : null;
            var mode = session.TryGetProperty("mode", out var modeElement) ? modeElement.GetString() : null;
            var total = session.TryGetProperty("amount_total", out var amountElement) && amountElement.TryGetInt64(out var amountTotal)
                ? amountTotal
                : -1;
            var requestIdText = metadata.TryGetProperty("serviceRequestId", out var metadataRequestId) ? metadataRequestId.GetString() : null;
            var expectedTotal = decimal.ToInt64(decimal.Round(payment.Amount * 100m, 0, MidpointRounding.AwayFromZero));
            if (!int.TryParse(requestIdText, NumberStyles.None, CultureInfo.InvariantCulture, out var requestId) ||
                requestId != payment.ServiceRequestId || !string.Equals(currency, "egp", StringComparison.OrdinalIgnoreCase) || mode != "payment" || total != expectedTotal)
                return BadRequest();

            payment.ProviderReference = paymentIntentId;
            if (eventType is "checkout.session.completed" or "checkout.session.async_payment_succeeded")
            {
                var paid = session.TryGetProperty("payment_status", out var paymentStatus) && paymentStatus.GetString() == "paid";
                if (!paid && eventType == "checkout.session.completed") return Ok(new { received = true });
                if (!paid) return BadRequest();
                if (payment.Status == PaymentStatus.Pending)
                {
                    payment.Status = PaymentStatus.Success;
                    if (payment.ServiceRequest.Artisan is not null)
                    {
                        payment.ServiceRequest.Artisan.Balance += payment.ArtisanEarnings;
                        context.Notifications.Add(new Notification
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = payment.ServiceRequest.Artisan.UserId,
                            Message = $"EGP {payment.ArtisanEarnings.ToString("0.00", CultureInfo.InvariantCulture)} was received for completed request #{payment.ServiceRequestId}.",
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }
            else if (payment.Status == PaymentStatus.Pending)
            {
                payment.Status = PaymentStatus.Failed;
            }

            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new { received = true });
        }
        catch (JsonException)
        {
            return BadRequest();
        }
        catch (KeyNotFoundException)
        {
            return BadRequest();
        }
    }
}
