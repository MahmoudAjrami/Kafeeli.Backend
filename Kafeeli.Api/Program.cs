using Kafeeli.Api.StartupExtensions;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Kafeeli.Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Keep startup simple: service registration is grouped in one extension method so Program.cs
// still reads like the normal ASP.NET Core request pipeline.
builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    // Apply existing EF Core migrations and seed required lookup/admin data when the API starts.
    // This keeps local development simple without changing the database model here.
    await context.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(context, userManager, roleManager);
}

if (app.Environment.IsDevelopment())
{
    // Swagger is enabled only in development so developers can test API endpoints easily.
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHsts();
app.UseHttpsRedirection();

// Authentication must run before Authorization. Authentication reads and validates the JWT;
// Authorization then checks policies and roles such as Sponsor or SuperAdmin.
app.UseAuthentication();
app.UseAuthorization();

// A tiny health endpoint is useful for checking whether the API process is running.
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    application = "Kafeeli.Api",
    timestampUtc = DateTime.UtcNow
}));

// Map attribute-routed controllers such as AuthController, UsersController, and SponsorsController.
app.MapControllers();

app.Run();
