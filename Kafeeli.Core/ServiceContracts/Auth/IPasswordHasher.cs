namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IPasswordHasher
{
    // Hashes the plain password before it is stored in the database.
    string HashPassword(string password);

    // Compares a login password with the stored password hash.
    bool VerifyPassword(string password, string passwordHash);
}
