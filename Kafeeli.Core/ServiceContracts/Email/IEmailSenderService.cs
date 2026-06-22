namespace Kafeeli.Core.ServiceContracts.Email;

public interface IEmailSenderService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}
