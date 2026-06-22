using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Auth;

public class AuthRegisterService : IAuthRegisterService
{
    private const string SponsorRoleName = "Sponsor";
    private const string GuardianRoleName = "Guardian";

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly IEmailVerificationService _emailVerificationService;

    public AuthRegisterService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IEmailVerificationService emailVerificationService)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _emailVerificationService = emailVerificationService;
    }

    public async Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        var errors = await ValidateUserUniquenessAsync(request.Email, request.PhoneNumber);

        if (errors.Count > 0)
        {
            return Result<RegisterResponse>.Failure(errors, "فشل إنشاء الحساب.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var normalizedPhoneNumber = request.PhoneNumber.Trim();

        var roleName = request.AccountType switch
        {
            RegistrationAccountType.Sponsor => SponsorRoleName,
            RegistrationAccountType.Guardian => GuardianRoleName,
            _ => string.Empty
        };

        var strategy = _context.Database.CreateExecutionStrategy();
        var registrationResult = await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var roleResult = await EnsureRoleExistsAsync(roleName);
                if (!roleResult.Success)
                {
                    await transaction.RollbackAsync();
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
                    await transaction.RollbackAsync();
                    return Result<RegisterResponse>.Failure(GetIdentityErrors(createResult), "فشل إنشاء الحساب.");
                }

                var addRoleResult = await _userManager.AddToRoleAsync(user, roleName);
                if (!addRoleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return Result<RegisterResponse>.Failure(GetIdentityErrors(addRoleResult), "فشل تعيين دور المستخدم.");
                }

                AddBusinessProfile(request, user.Id, now);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                var response = new RegisterResponse
                {
                    UserId = user.Id,
                    Email = user.Email ?? string.Empty,
                    FullName = user.FullName,
                    Roles = new List<string> { roleName }
                };

                return Result<RegisterResponse>.SuccessResult(
                    response,
                    "تم إنشاء الحساب بنجاح. يرجى تأكيد بريدك الإلكتروني.");
            }
            catch
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                throw;
            }
        });

        if (!registrationResult.Success)
        {
            return registrationResult;
        }

        await _emailVerificationService.SendInitialEmailConfirmationAsync(new SendEmailConfirmationRequest
        {
            Email = registrationResult.Data?.Email ?? string.Empty
        });

        return registrationResult;
    }

    private void AddBusinessProfile(RegisterRequest request, Guid userId, DateTime now)
    {
        if (request.AccountType == RegistrationAccountType.Sponsor)
        {
            _context.Sponsors.Add(new Sponsor
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FirstName = request.FirstName.Trim(),
                FatherName = request.FatherName.Trim(),
                GrandfatherName = request.GrandfatherName.Trim(),
                FamilyName = request.FamilyName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                City = request.City.Trim(),
                Country = request.Country.Trim(),
                ProfileImagePath = null,
                CreatedAt = now
            });
        }

        if (request.AccountType == RegistrationAccountType.Guardian)
        {
            _context.Guardians.Add(new Guardian
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                FirstName = request.FirstName.Trim(),
                FatherName = request.FatherName.Trim(),
                GrandfatherName = request.GrandfatherName.Trim(),
                FamilyName = request.FamilyName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Address = null,
                City = request.City.Trim(),
                Country = request.Country.Trim(),
                Occupation = null,
                MonthlyIncome = null,
                VerificationStatus = VerificationStatus.Pending,
                CreatedAt = now
            });
        }
    }

    private async Task<List<string>> ValidateUserUniquenessAsync(string email, string phoneNumber)
    {
        var errors = new List<string>();

        if (!string.IsNullOrWhiteSpace(email))
        {
            var normalizedEmail = NormalizeEmail(email);
            var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);

            if (existingUser != null)
            {
                errors.Add("البريد الإلكتروني مستخدم مسبقًا.");
            }
        }

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var normalizedPhoneNumber = phoneNumber.Trim();
            var phoneExists = await _context.Set<ApplicationUser>()
                .AnyAsync(user => user.PhoneNumber == normalizedPhoneNumber);

            if (phoneExists)
            {
                errors.Add("رقم الهاتف مستخدم مسبقًا.");
            }
        }

        return errors;
    }

    private async Task<Result<RegisterResponse>> EnsureRoleExistsAsync(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            return Result<RegisterResponse>.Failure("نوع الحساب غير صحيح.");
        }

        var roleExists = await _roleManager.RoleExistsAsync(roleName);

        if (roleExists)
        {
            return Result<RegisterResponse>.SuccessResult("دور المستخدم موجود.");
        }

        var createRoleResult = await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));

        if (!createRoleResult.Succeeded)
        {
            return Result<RegisterResponse>.Failure(GetIdentityErrors(createRoleResult), "فشل تعيين دور المستخدم.");
        }

        return Result<RegisterResponse>.SuccessResult("تم إنشاء دور المستخدم.");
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
            UserName = normalizedEmail,
            Email = normalizedEmail,
            PhoneNumber = normalizedPhoneNumber,
            EmailConfirmed = false,
            IsActive = true,
            CreatedAt = now
        };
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

    private static List<string> GetIdentityErrors(IdentityResult result)
    {
        return result.Errors
            .Select(error => error.Code switch
            {
                "PasswordTooShort" => "كلمة المرور قصيرة جدًا.",
                "PasswordRequiresNonAlphanumeric" => "كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل.",
                "PasswordRequiresDigit" => "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.",
                "PasswordRequiresLower" => "كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل.",
                "PasswordRequiresUpper" => "كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل.",
                "DuplicateEmail" or "DuplicateUserName" => "البريد الإلكتروني مستخدم مسبقًا.",
                "InvalidEmail" => "صيغة البريد الإلكتروني غير صحيحة.",
                _ => "فشل إنشاء الحساب."
            })
            .Distinct()
            .ToList();
    }
}
