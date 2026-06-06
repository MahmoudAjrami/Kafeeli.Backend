using Kafeeli.Core.ServiceContracts.Auth;

namespace Kafeeli.Infrastructure.Auth;

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        // Store a hash of the password, never the plain password text.
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        // BCrypt verifies the plain password against the saved hash during login.
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
