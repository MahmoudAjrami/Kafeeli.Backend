using Microsoft.AspNetCore.Identity;

namespace Kafeeli.Domain.Entities;

// ApplicationUser is the future replacement for the custom User entity.
// Phase 1 keeps both classes side by side so the existing authentication flow stays unchanged.
public class ApplicationUser : IdentityUser<Guid>
{
    // IdentityUser<Guid> already provides Id, Email, PasswordHash, PhoneNumber,
    // normalized fields, lockout fields, security stamps, and other authentication data.
    // Kafeeli-specific profile fields live here because they are part of our user model.
    public string FirstName { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public string GrandfatherName { get; set; } = string.Empty;

    public string FamilyName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // These navigation properties connect the Identity user to Kafeeli business profiles.
    // They are not wired into DbContext yet; that will happen in a later Identity phase.
    public Sponsor? Sponsor { get; set; }

    public Guardian? Guardian { get; set; }

    public Admin? Admin { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public ICollection<EmailConfirmationResendRequest> EmailConfirmationResendRequests { get; set; } = new List<EmailConfirmationResendRequest>();

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

}
