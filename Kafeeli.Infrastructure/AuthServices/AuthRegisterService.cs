using System.Net.Mail;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kafeeli.Infrastructure.Auth;

public class AuthRegisterService : IAuthRegisterService
{
    private const int AccessTokenExpirationMinutes = 60;
    private const int RefreshTokenExpirationDays = 7;
    private const string SponsorRoleName = "Sponsor";
    private const string GuardianRoleName = "Guardian";

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IdentityOptions _identityOptions;

    public AuthRegisterService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IOptions<IdentityOptions> identityOptions)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _identityOptions = identityOptions.Value;
    }

    public async Task<Result<AuthResponse>> RegisterSponsorAsync(SponsorRegisterRequest request)
    {
        // UserManager creates Identity users and hashes passwords. New registrations no longer
        // write to the legacy custom auth tables.
        var errors = ValidateSponsorRegisterRequest(request);
        errors.AddRange(ValidateIdentityRegisterRequest(request.Email, request.Password));
        errors.AddRange(await ValidateUserUniquenessAsync(request.Email, request.PhoneNumber));

        if (errors.Count > 0)
        {
            return Result<AuthResponse>.Failure(errors, "Registration failed.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var normalizedPhoneNumber = request.PhoneNumber.Trim();

        var roleResult = await EnsureRoleExistsAsync(SponsorRoleName);
        if (!roleResult.Success)
        {
            return roleResult;
        }

        var now = DateTime.UtcNow;
        var user = CreateApplicationUser(
            request.FirstName,
            request.FatherName,
            request.GrandfatherName,
            request.FamilyName,
            normalizedEmail,
            normalizedPhoneNumber,
            now);

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(GetIdentityErrors(createResult), "Registration failed.");
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, SponsorRoleName);
        if (!addRoleResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(GetIdentityErrors(addRoleResult), "Registration failed.");
        }

        _context.Sponsors.Add(new Sponsor
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            FirstName = request.FirstName.Trim(),
            FatherName = request.FatherName.Trim(),
            GrandfatherName = request.GrandfatherName.Trim(),
            FamilyName = request.FamilyName.Trim(),
            CreatedAt = now
        });

        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        _context.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now));

        await _context.SaveChangesAsync();

        var authResponse = await CreateAuthResponseAsync(user, new[] { SponsorRoleName }, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Registration successful.");
    }

    public async Task<Result<AuthResponse>> RegisterGuardianAsync(GuardianRegisterRequest request)
    {
        // Guardian registration also uses Identity for the login account, while Guardian remains
        // a Kafeeli business profile linked by UserId.
        var errors = ValidateGuardianRegisterRequest(request);
        errors.AddRange(ValidateIdentityRegisterRequest(request.Email, request.Password));
        errors.AddRange(await ValidateUserUniquenessAsync(request.Email, request.PhoneNumber));

        if (errors.Count > 0)
        {
            return Result<AuthResponse>.Failure(errors, "Registration failed.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var normalizedPhoneNumber = request.PhoneNumber.Trim();

        var roleResult = await EnsureRoleExistsAsync(GuardianRoleName);
        if (!roleResult.Success)
        {
            return roleResult;
        }

        var now = DateTime.UtcNow;
        var user = CreateApplicationUser(
            request.FirstName,
            request.FatherName,
            request.GrandfatherName,
            request.FamilyName,
            normalizedEmail,
            normalizedPhoneNumber,
            now);

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(GetIdentityErrors(createResult), "Registration failed.");
        }

        var addRoleResult = await _userManager.AddToRoleAsync(user, GuardianRoleName);
        if (!addRoleResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(GetIdentityErrors(addRoleResult), "Registration failed.");
        }

        _context.Guardians.Add(new Guardian
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            FirstName = request.FirstName.Trim(),
            FatherName = request.FatherName.Trim(),
            GrandfatherName = request.GrandfatherName.Trim(),
            FamilyName = request.FamilyName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            Occupation = request.Occupation?.Trim() ?? string.Empty,
            MonthlyIncome = request.MonthlyIncome,
            VerificationStatus = VerificationStatus.Pending,
            CreatedAt = now
        });

        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        _context.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now));

        await _context.SaveChangesAsync();

        var authResponse = await CreateAuthResponseAsync(user, new[] { GuardianRoleName }, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Registration successful.");
    }

    private static List<string> ValidateSponsorRegisterRequest(SponsorRegisterRequest request)
    {
        var errors = new List<string>();

        AddNameValidationErrors(
            errors,
            request.FirstName,
            request.FatherName,
            request.GrandfatherName,
            request.FamilyName);

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        AddPhoneNumberValidationErrors(errors, request.PhoneNumber);

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ConfirmPassword))
        {
            errors.Add("Confirm password is required.");
        }
        else if (request.Password != request.ConfirmPassword)
        {
            errors.Add("Password and confirm password do not match.");
        }

        return errors;
    }

    private static List<string> ValidateGuardianRegisterRequest(GuardianRegisterRequest request)
    {
        var errors = new List<string>();

        AddNameValidationErrors(
            errors,
            request.FirstName,
            request.FatherName,
            request.GrandfatherName,
            request.FamilyName);

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        AddPhoneNumberValidationErrors(errors, request.PhoneNumber);

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Address))
        {
            errors.Add("Address is required.");
        }

        if (string.IsNullOrWhiteSpace(request.City))
        {
            errors.Add("City is required.");
        }

        if (request.MonthlyIncome.HasValue && request.MonthlyIncome < 0)
        {
            errors.Add("Monthly income cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(request.ConfirmPassword))
        {
            errors.Add("Confirm password is required.");
        }
        else if (request.Password != request.ConfirmPassword)
        {
            errors.Add("Password and confirm password do not match.");
        }

        return errors;
    }

    private List<string> ValidateIdentityRegisterRequest(string email, string password)
    {
        var errors = new List<string>();

        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
        {
            errors.Add("Email format is invalid.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return errors;
        }

        var passwordOptions = _identityOptions.Password;

        if (password.Length < passwordOptions.RequiredLength)
        {
            errors.Add($"Password must be at least {passwordOptions.RequiredLength} characters.");
        }

        if (passwordOptions.RequiredUniqueChars > 1 && password.Distinct().Count() < passwordOptions.RequiredUniqueChars)
        {
            errors.Add($"Password must use at least {passwordOptions.RequiredUniqueChars} different characters.");
        }

        if (passwordOptions.RequireNonAlphanumeric && password.All(char.IsLetterOrDigit))
        {
            errors.Add("Password must contain at least one non-alphanumeric character.");
        }

        if (passwordOptions.RequireDigit && !password.Any(char.IsDigit))
        {
            errors.Add("Password must contain at least one digit.");
        }

        if (passwordOptions.RequireLowercase && !password.Any(char.IsLower))
        {
            errors.Add("Password must contain at least one lowercase letter.");
        }

        if (passwordOptions.RequireUppercase && !password.Any(char.IsUpper))
        {
            errors.Add("Password must contain at least one uppercase letter.");
        }

        return errors;
    }

    private async Task<List<string>> ValidateUserUniquenessAsync(string email, string phoneNumber)
    {
        var errors = new List<string>();

        if (!string.IsNullOrWhiteSpace(email))
        {
            var normalizedEmail = NormalizeEmail(email);
            var identityNormalizedEmail = _userManager.NormalizeEmail(normalizedEmail);
            var emailExists = await _context.Set<ApplicationUser>()
                .AnyAsync(user =>
                    user.NormalizedEmail == identityNormalizedEmail ||
                    user.Email == normalizedEmail);

            if (emailExists)
            {
                errors.Add("Email is already registered.");
            }
        }

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var normalizedPhoneNumber = phoneNumber.Trim();
            var phoneExists = await _context.Set<ApplicationUser>()
                .AnyAsync(user => user.PhoneNumber == normalizedPhoneNumber);

            if (phoneExists)
            {
                errors.Add("Phone number is already registered.");
            }
        }

        return errors;
    }

    private async Task<List<string>> ValidateGuardianUniquenessAsync(string nationalId)
    {
        var errors = new List<string>();

        if (!string.IsNullOrWhiteSpace(nationalId))
        {
            var normalizedNationalId = nationalId.Trim();
            var nationalIdExists = await _context.Guardians
                .AnyAsync(guardian => guardian.NationalId == normalizedNationalId);

            if (nationalIdExists)
            {
                errors.Add("National ID is already registered.");
            }
        }

        return errors;
    }

    private async Task<Result<AuthResponse>> EnsureRoleExistsAsync(string roleName)
    {
        // RoleManager prepares Identity roles. Identity roles replace the custom role table
        // for all new registrations from this phase forward.
        var roleExists = await _roleManager.RoleExistsAsync(roleName);

        if (roleExists)
        {
            return Result<AuthResponse>.SuccessResult("Role exists.");
        }

        var createRoleResult = await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));

        if (!createRoleResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(GetIdentityErrors(createRoleResult), "Registration failed.");
        }

        return Result<AuthResponse>.SuccessResult("Role created.");
    }

    private static ApplicationUser CreateApplicationUser(
        string firstName,
        string fatherName,
        string grandfatherName,
        string familyName,
        string normalizedEmail,
        string normalizedPhoneNumber,
        DateTime now)
    {
        var trimmedFirstName = firstName.Trim();
        var trimmedFatherName = fatherName.Trim();
        var trimmedGrandfatherName = grandfatherName.Trim();
        var trimmedFamilyName = familyName.Trim();

        return new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = trimmedFirstName,
            FatherName = trimmedFatherName,
            GrandfatherName = trimmedGrandfatherName,
            FamilyName = trimmedFamilyName,
            FullName = BuildFullName(trimmedFirstName, trimmedFatherName, trimmedGrandfatherName, trimmedFamilyName),
            // UserName is set to email because Kafeeli uses email-based login.
            UserName = normalizedEmail,
            Email = normalizedEmail,
            PhoneNumber = normalizedPhoneNumber,
            // Identity owns EmailConfirmed. Sponsor and Guardian registrations start false
            // and become confirmed only after the email confirmation token is verified.
            EmailConfirmed = false,
            IsActive = true,
            CreatedAt = now
        };
    }

    private static void AddNameValidationErrors(
        List<string> errors,
        string firstName,
        string fatherName,
        string grandfatherName,
        string familyName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            errors.Add("First name is required.");
        }

        if (string.IsNullOrWhiteSpace(fatherName))
        {
            errors.Add("Father name is required.");
        }

        if (string.IsNullOrWhiteSpace(grandfatherName))
        {
            errors.Add("Grandfather name is required.");
        }

        if (string.IsNullOrWhiteSpace(familyName))
        {
            errors.Add("Family name is required.");
        }
    }

    private static void AddPhoneNumberValidationErrors(List<string> errors, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            errors.Add("Phone number is required.");
            return;
        }

        if (!IsValidInternationalPhoneNumber(phoneNumber))
        {
            errors.Add("Phone number must be in international format, for example +970593205941.");
        }
    }

    private static bool IsValidInternationalPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return false;
        }

        var trimmedPhoneNumber = phoneNumber.Trim();

        if (!trimmedPhoneNumber.StartsWith("+", StringComparison.Ordinal))
        {
            return false;
        }

        var digits = trimmedPhoneNumber[1..];

        return digits.Length is >= 8 and <= 15
            && digits.All(char.IsDigit);
    }

    private static string BuildFullName(
        string firstName,
        string fatherName,
        string grandfatherName,
        string familyName)
    {
        return string.Join(" ", new[]
        {
            firstName?.Trim(),
            fatherName?.Trim(),
            grandfatherName?.Trim(),
            familyName?.Trim()
        }.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var mailAddress = new MailAddress(email);
            return mailAddress.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private RefreshToken CreateRefreshToken(Guid userId, string refreshToken, DateTime now)
    {
        // RefreshToken remains custom because JWT refresh-token rotation is app-specific.
        // The token is still hashed before storage so a leaked database does not expose usable tokens.
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = _passwordHasher.HashPassword(refreshToken),
            ExpiresAt = now.AddDays(RefreshTokenExpirationDays),
            CreatedAt = now
        };
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        ApplicationUser user,
        IEnumerable<string> roles,
        string refreshToken,
        DateTime now)
    {
        var roleList = roles.ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(user, roleList);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = now.AddMinutes(AccessTokenExpirationMinutes),
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roleList
        };
    }

    private static List<string> GetIdentityErrors(IdentityResult result)
    {
        return result.Errors
            .Select(error => error.Code is "DuplicateEmail" or "DuplicateUserName"
                ? "Email is already registered."
                : error.Description)
            .Distinct()
            .ToList();
    }
}
