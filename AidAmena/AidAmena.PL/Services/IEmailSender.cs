namespace AidAmena.PL.Services;

public interface IEmailSender
{
    Task SendVerificationCodeAsync(string email, string name, string code, CancellationToken cancellationToken = default);
}
