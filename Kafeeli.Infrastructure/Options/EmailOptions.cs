namespace Kafeeli.Infrastructure.Options;

public class EmailOptions
{
    // SMTP settings are loaded from configuration so the email server can change
    // without changing application code.
    public string SmtpHost { get; set; } = string.Empty;

    public int SmtpPort { get; set; }

    public string SenderName { get; set; } = string.Empty;

    public string SenderEmail { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    // Keep the SMTP password secret. Store the real value in User Secrets or
    // environment variables, not in source code.
    public string Password { get; set; } = string.Empty;

    public bool EnableSsl { get; set; }

    // FrontendBaseUrl is used to build clickable email links.
    public string FrontendBaseUrl { get; set; } = string.Empty;
}
