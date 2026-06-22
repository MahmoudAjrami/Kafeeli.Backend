using Kafeeli.Api.StartupExtensions;
using Kafeeli.Core.Common;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureServices(builder.Configuration);

var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:5173";

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(frontendUrl)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
        var logger = context.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("GlobalExceptionHandler");

        if (exceptionFeature?.Error is not null)
        {
            logger.LogError(exceptionFeature.Error, "Unhandled API exception.");
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var response = Result<object>.Failure("حدث خطأ غير متوقع. يرجى المحاولة لاحقًا.");
        await context.Response.WriteAsJsonAsync(response);
    });
});

if (app.Environment.IsDevelopment() || app.Environment.IsStaging() || app.Environment.IsProduction())
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
    var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? builder.Configuration["Jwt:Key"];

    logger.LogInformation(
        "Starting {ApplicationName} in {EnvironmentName}. DefaultConnection configured: {HasDefaultConnection}. JWT signing key configured: {HasJwtSigningKey}.",
        app.Environment.ApplicationName,
        app.Environment.EnvironmentName,
        !string.IsNullOrWhiteSpace(defaultConnection),
        !string.IsNullOrWhiteSpace(jwtSecretKey));
}

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHsts();
app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

// Authentication must run before Authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "Kafeeli.Api",
    timestampUtc = DateTime.UtcNow
}));

app.MapControllers();

app.Run();
