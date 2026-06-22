using System.Text;
using Kafeeli.Core.Common;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Core.ServiceContracts.Email;
using Kafeeli.Core.ServiceContracts.Families;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.Guardians;
using Kafeeli.Core.ServiceContracts.Sponsors;
using Kafeeli.Core.ServiceContracts.Users;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Auth;
using Kafeeli.Infrastructure.Data;
using Kafeeli.Infrastructure.EmailServices;
using Kafeeli.Infrastructure.Families;
using Kafeeli.Infrastructure.GuardianDocuments;
using Kafeeli.Infrastructure.Guardians;
using Kafeeli.Infrastructure.Options;
using Kafeeli.Infrastructure.Sponsors;
using Kafeeli.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Kafeeli.Api.StartupExtensions;

public static class ConfigureServicesExtensions
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }));

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            options.User.RequireUniqueEmail = true;

            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<EmailOptions>(configuration.GetSection("Email"));
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT options are not configured.");

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthRegisterService, AuthRegisterService>();
        services.AddScoped<IAuthLoginService, AuthLoginService>();
        services.AddScoped<IAuthRefreshTokenService, AuthRefreshTokenService>();
        services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        services.AddScoped<IEmailSenderService, EmailSenderService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<ICurrentUserGetterService, CurrentUserGetterService>();
        services.AddScoped<ISponsorGetterService, SponsorGetterService>();
        services.AddScoped<ISponsorUpdaterService, SponsorUpdaterService>();
        services.AddScoped<IGuardianGetterService, GuardianGetterService>();
        services.AddScoped<IGuardianUpdaterService, GuardianUpdaterService>();
        services.AddScoped<IGuardianDocumentGetterService, GuardianDocumentGetterService>();
        services.AddScoped<IGuardianDocumentUploaderService, GuardianDocumentUploaderService>();
        services.AddScoped<IAdminGuardianDocumentGetterService, AdminGuardianDocumentGetterService>();
        services.AddScoped<IAdminGuardianDocumentReviewService, AdminGuardianDocumentReviewService>();
        services.AddScoped<IAdminGuardianVerificationGetterService, AdminGuardianVerificationGetterService>();
        services.AddScoped<IAdminGuardianVerificationReviewService, AdminGuardianVerificationReviewService>();
        services.AddScoped<IFamilyCreatorService, FamilyCreatorService>();
        services.AddScoped<IFamilyGetterService, FamilyGetterService>();
        services.AddScoped<IFamilyUpdaterService, FamilyUpdaterService>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearer");

                        logger.LogWarning(
                            context.Exception,
                            "JWT authentication failed: {Message}",
                            context.Exception.Message);

                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearer");

                        logger.LogWarning(
                            "JWT challenge triggered. Error: {Error}. Description: {ErrorDescription}",
                            context.Error,
                            context.ErrorDescription);

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        services.AddControllers();
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState.Values
                    .SelectMany(value => value.Errors)
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? error.Exception?.Message ?? "البيانات المدخلة غير صحيحة."
                        : error.ErrorMessage)
                    .Where(errorMessage => !string.IsNullOrWhiteSpace(errorMessage))
                    .Distinct()
                    .ToList();

                var response = Result<object>.Failure(errors, "فشل التحقق من البيانات.");

                return new BadRequestObjectResult(response);
            };
        });

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste a placeholder or development JWT access token only. Do not include the 'Bearer ' prefix."
            });

            options.AddSecurityRequirement(openApiDocument => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer", openApiDocument),
                    new List<string>()
                }
            });

            var apiXmlPath = Path.Combine(AppContext.BaseDirectory, "Kafeeli.Api.xml");

            if (File.Exists(apiXmlPath))
            {
                options.IncludeXmlComments(apiXmlPath);
            }

            var coreXmlPath = Path.Combine(AppContext.BaseDirectory, "Kafeeli.Core.xml");

            if (File.Exists(coreXmlPath))
            {
                options.IncludeXmlComments(coreXmlPath);
            }
        });

        return services;
    }
}
