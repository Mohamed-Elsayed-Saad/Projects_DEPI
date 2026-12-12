using System.Net;
using System.Net.Mail;

namespace AidAmena.PL.Services;

public sealed class SmtpEmailSender(IConfiguration configuration) : IEmailSender
{
    public async Task SendVerificationCodeAsync(string email, string name, string code, CancellationToken cancellationToken = default)
    {
        var host = configuration["Smtp:Host"];
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        var from = configuration["Smtp:From"];
        var port = configuration.GetValue<int?>("Smtp:Port") ?? 587;
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from))
            throw new InvalidOperationException("SMTP settings are missing.");

        using var message = new MailMessage
        {
            From = new MailAddress(from, "Aid Amena"),
            Subject = "Your Aid Amena verification code",
            Body = $"Hello {WebUtility.HtmlEncode(name)},\n\nYour verification code is {code}. It expires in 10 minutes. If you did not request it, ignore this message.",
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(email));

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = configuration.GetValue("Smtp:EnableSsl", true),
            Credentials = new NetworkCredential(username, password)
        };
        cancellationToken.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, cancellationToken);
    }
}
