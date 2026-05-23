using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Auth;
using Kafeeli.Application.Interfaces.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private const int AccessTokenExpirationMinutes = 60;
    private const int RefreshTokenExpirationDays = 7;

    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var errors = ValidateRegisterRequest(request);

        if (request.Role == UserRoleType.Guardian)
        {
            errors.Add("Guardian profile details are required for guardian registration.");
        }

        if (errors.Count > 0)
        {
            return Result<AuthResponse>.Failure(errors, "Registration failed.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var normalizedPhoneNumber = request.PhoneNumber.Trim();

        var emailExists = await _context.Users
            .AnyAsync(user => user.Email.ToLower() == normalizedEmail);

        if (emailExists)
        {
            return Result<AuthResponse>.Failure("Email is already registered.");
        }

        var phoneExists = await _context.Users
            .AnyAsync(user => user.PhoneNumber == normalizedPhoneNumber);

        if (phoneExists)
        {
            return Result<AuthResponse>.Failure("Phone number is already registered.");
        }

        var now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = normalizedPhoneNumber,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            IsEmailVerified = false,
            IsActive = true,
            CreatedAt = now
        };

        user.UserRoles.Add(new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Role = request.Role,
            CreatedAt = now
        });

        if (request.Role == UserRoleType.Sponsor)
        {
            user.Sponsor = new Sponsor
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CreatedAt = now
            };
        }

        var roles = new[] { request.Role };
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now));

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var authResponse = await CreateAuthResponseAsync(user, roles, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Registration successful.");
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var errors = ValidateLoginRequest(request);

        if (errors.Count > 0)
        {
            return Result<AuthResponse>.Failure(errors, "Login failed.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);

        var user = await _context.Users
            .Include(user => user.UserRoles)
            .FirstOrDefaultAsync(user => user.Email.ToLower() == normalizedEmail);

        if (user is null)
        {
            return Result<AuthResponse>.Failure("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Result<AuthResponse>.Failure("User account is inactive.");
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Result<AuthResponse>.Failure("Invalid email or password.");
        }

        var now = DateTime.UtcNow;
        var roles = user.UserRoles.Select(userRole => userRole.Role).ToList();
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now));
        await _context.SaveChangesAsync();

        var authResponse = await CreateAuthResponseAsync(user, roles, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Login successful.");
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result<AuthResponse>.Failure("Refresh token is required.");
        }

        var now = DateTime.UtcNow;

        var refreshTokens = await _context.RefreshTokens
            .Include(refreshToken => refreshToken.User)
            .ThenInclude(user => user.UserRoles)
            .Where(refreshToken =>
                refreshToken.RevokedAt == null &&
                refreshToken.ExpiresAt > now &&
                refreshToken.User.IsActive)
            .ToListAsync();

        var matchedRefreshToken = refreshTokens
            .FirstOrDefault(refreshToken =>
                _passwordHasher.VerifyPassword(request.RefreshToken, refreshToken.TokenHash));

        if (matchedRefreshToken is null)
        {
            return Result<AuthResponse>.Failure("Invalid refresh token.");
        }

        matchedRefreshToken.RevokedAt = now;
        matchedRefreshToken.UpdatedAt = now;

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(CreateRefreshToken(matchedRefreshToken.UserId, newRefreshToken, now));
        await _context.SaveChangesAsync();

        var roles = matchedRefreshToken.User.UserRoles.Select(userRole => userRole.Role).ToList();
        var authResponse = await CreateAuthResponseAsync(matchedRefreshToken.User, roles, newRefreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Token refreshed successfully.");
    }

    public Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request)
    {
        return Task.FromResult(Result<bool>.Failure("This feature is not implemented yet."));
    }

    public Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        return Task.FromResult(Result<bool>.Failure("This feature is not implemented yet."));
    }

    public Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        return Task.FromResult(Result<bool>.Failure("This feature is not implemented yet."));
    }

    private static List<string> ValidateRegisterRequest(RegisterRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            errors.Add("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.PhoneNumber))
        {
            errors.Add("Phone number is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        if (request.Role is not UserRoleType.Sponsor and not UserRoleType.Guardian)
        {
            errors.Add("Only sponsor and guardian registration is allowed.");
        }

        return errors;
    }

    private static List<string> ValidateLoginRequest(LoginRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        return errors;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private RefreshToken CreateRefreshToken(Guid userId, string refreshToken, DateTime now)
    {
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
        User user,
        IEnumerable<UserRoleType> roles,
        string refreshToken,
        DateTime now)
    {
        var roleList = roles.ToList();
        var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(user, roleList);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = now.AddMinutes(AccessTokenExpirationMinutes),
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Roles = roleList.Select(role => role.ToString()).ToList()
        };
    }
}
