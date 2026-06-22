using Kafeeli.Core.ServiceContracts.Email;
using Kafeeli.Infrastructure.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Kafeeli.Infrastructure.EmailServices;

public class EmailSenderService : IEmailSenderService
{
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<EmailSenderService> _logger;

    public EmailSenderService(
        IOptions<EmailOptions> emailOptions,
        ILogger<EmailSenderService> logger)
    {
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        ValidateEmailOptions();

        if (string.IsNullOrWhiteSpace(toEmail))
        {
            throw new InvalidOperationException("Recipient email is required.");
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new InvalidOperationException("Email subject is required.");
        }

        if (string.IsNullOrWhiteSpace(htmlBody))
        {
            throw new InvalidOperationException("Email body is required.");
        }

        // MimeMessage builds the email message, including sender, recipient, subject, and body.
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_emailOptions.SenderName, _emailOptions.SenderEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

        // HTML body allows the verification link to be clickable in the user's email client.
        message.Body = new BodyBuilder
        {
            HtmlBody = htmlBody
        }.ToMessageBody();

        var secureSocketOptions = SecureSocketOptions.None;

        if (_emailOptions.EnableSsl)
        {
            secureSocketOptions = SecureSocketOptions.StartTls;
        }

        // MailKit SmtpClient sends the message through the configured SMTP server.
        using var smtpClient = new SmtpClient();

        _logger.LogInformation(
            "Sending email to {ToEmail} with subject {Subject}.",
            toEmail,
            subject);

        await smtpClient.ConnectAsync(
            _emailOptions.SmtpHost,
            _emailOptions.SmtpPort,
            secureSocketOptions);

        // The SMTP password must stay secret. Never log it or return it from an API.
        await smtpClient.AuthenticateAsync(_emailOptions.Username, _emailOptions.Password);
        await smtpClient.SendAsync(message);
        await smtpClient.DisconnectAsync(true);

        _logger.LogInformation(
            "Email sent to {ToEmail} with subject {Subject}.",
            toEmail,
            subject);
    }

    private void ValidateEmailOptions()
    {
        if (string.IsNullOrWhiteSpace(_emailOptions.SmtpHost))
        {
            throw new InvalidOperationException("Email SMTP host is not configured.");
        }

        if (_emailOptions.SmtpPort <= 0)
        {
            throw new InvalidOperationException("Email SMTP port is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_emailOptions.SenderName))
        {
            throw new InvalidOperationException("Email sender name is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_emailOptions.SenderEmail))
        {
            throw new InvalidOperationException("Email sender address is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_emailOptions.Username))
        {
            throw new InvalidOperationException("Email SMTP username is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_emailOptions.Password))
        {
            throw new InvalidOperationException("Email SMTP password is not configured.");
        }
    }
}
