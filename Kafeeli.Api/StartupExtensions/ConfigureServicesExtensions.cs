using System.Text;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Core.ServiceContracts.Sponsors;
using Kafeeli.Core.ServiceContracts.Users;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Auth;
using Kafeeli.Infrastructure.Data;
using Kafeeli.Infrastructure.Options;
using Kafeeli.Infrastructure.Sponsors;
using Kafeeli.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Kafeeli.Api.StartupExtensions;

public static class ConfigureServicesExtensions
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext is registered with DI so services can use EF Core to query and save database data.
        // AddDbContext uses a scoped lifetime by default, which is appropriate for one web request.
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Identity handles users, roles, password hashing, password reset tokens,
        // and email confirmation tokens. JWT bearer authentication still protects
        // the API endpoints, so Identity and JWT can work together: Identity manages
        // account data, while JWT carries the authenticated user's claims to the API.
        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
        {
            // Identity will enforce unique emails for login accounts.
            options.User.RequireUniqueEmail = true;

            // Keep password rules clear and simple for now.
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            // For development, do not require email confirmation before sign-in.
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // JWT settings are read from appsettings.json into JwtOptions so token setup is not hardcoded.
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        var jwtOptions = configuration.GetSection("Jwt").Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT options are not configured.");

        // AddScoped creates one service instance per HTTP request. This works well with AppDbContext,
        // which is also scoped to the current request.
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuthRegisterService, AuthRegisterService>();
        services.AddScoped<IAuthLoginService, AuthLoginService>();
        services.AddScoped<IAuthRefreshTokenService, AuthRefreshTokenService>();
        services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<ICurrentUserGetterService, CurrentUserGetterService>();
        services.AddScoped<ISponsorGetterService, SponsorGetterService>();
        services.AddScoped<ISponsorUpdaterService, SponsorUpdaterService>();

        // Authentication checks who the caller is. Keep Identity for user management, but make
        // JWT bearer the API default so unauthorized API requests return 401 instead of a cookie redirect.
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // These validation rules must match the token values created by JwtTokenService.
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

                // These logs help when a token is missing, expired, malformed, or signed incorrectly.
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

        // Authorization checks what the authenticated caller is allowed to do, such as role checks.
        services.AddAuthorization();

        // Controllers expose the Web API endpoints in the Controllers folder.
        services.AddControllers();

        // Swagger/OpenAPI lists the endpoints and lets us test them during development.
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            // Bearer configuration adds the Authorize button in Swagger so JWT-protected endpoints
            // can be tested by pasting an access token.
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste the raw JWT access token only. Do not include the 'Bearer ' prefix."
            });

            // This tells Swagger that secured endpoints can use the Bearer token scheme above.
            options.AddSecurityRequirement(openApiDocument => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("Bearer", openApiDocument),
                    new List<string>()
                }
            });
        });

        return services;
    }
}
