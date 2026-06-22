namespace Kafeeli.Infrastructure.Options;

public class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public string Key
    {
        get => SecretKey;
        set => SecretKey = value;
    }

    public int AccessTokenExpirationMinutes { get; set; } = 60;

    public int ExpiryMinutes
    {
        get => AccessTokenExpirationMinutes;
        set => AccessTokenExpirationMinutes = value;
    }

    public int RefreshTokenExpirationDays { get; set; } = 7;

    public int RememberMeRefreshTokenExpirationDays { get; set; } = 30;
}
