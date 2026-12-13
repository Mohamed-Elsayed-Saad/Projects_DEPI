using System.Net.Http.Json;

namespace AidAmena.PL.Services;

public sealed class EmailJsEmailSender(HttpClient httpClient, IConfiguration configuration) : IEmailSender
{
    private static readonly Uri SendEndpoint = new("https://api.emailjs.com/api/v1.0/email/send");

    public async Task SendVerificationCodeAsync(string email, string name, string code, string purpose, CancellationToken cancellationToken = default)
    {
        var serviceId = configuration["EmailJs:ServiceId"];
        var templateId = configuration["EmailJs:TemplateId"];
        var publicKey = configuration["EmailJs:PublicKey"];
        var privateKey = configuration["EmailJs:PrivateKey"];

        if (string.IsNullOrWhiteSpace(serviceId) || string.IsNullOrWhiteSpace(templateId) ||
            string.IsNullOrWhiteSpace(publicKey) || string.IsNullOrWhiteSpace(privateKey))
        {
            throw new InvalidOperationException("EmailJS settings are missing. Configure ServiceId, TemplateId, PublicKey, and PrivateKey.");
        }

        var request = new
        {
            service_id = serviceId,
            template_id = templateId,
            user_id = publicKey,
            accessToken = privateKey,
            template_params = new
            {
                email,
                purpose,
                otp_code = code,
                valid_minutes = 10,
                app_name = "إيد أمينة"
            }
        };

        using var response = await httpClient.PostAsJsonAsync(SendEndpoint, request, cancellationToken);
        if (response.IsSuccessStatusCode)
            return;

        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            $"EmailJS rejected the OTP email (HTTP {(int)response.StatusCode}): {responseText}",
            inner: null,
            statusCode: response.StatusCode);
    }
}
