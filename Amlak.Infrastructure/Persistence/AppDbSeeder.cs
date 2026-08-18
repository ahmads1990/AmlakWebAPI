using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Domain.Common;
using Amlak.Domain.Entities.Identity;
using Amlak.Domain.Enums;
using Amlak.Infrastructure.Security;

namespace Amlak.Infrastructure.Persistence;

public class AppDbSeeder
{
    private readonly AppDbContext _context;
    private readonly ILogger<AppDbSeeder> _logger;

    public AppDbSeeder(AppDbContext context, ILogger<AppDbSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            if (await _context.Database.GetPendingMigrationsAsync() is { } pending && pending.Any())
            {
                _logger.LogInformation("Applying pending EF Core migrations...");
                await _context.Database.MigrateAsync();
            }

            // Seed Admin User
            if (!await _context.Users.AnyAsync(u => u.Email == "admin@amlak.com"))
            {
                _logger.LogInformation("Seeding default administrator account...");
                var adminUser = new AppUser
                {
                    FullName = "Amlak System Admin",
                    Email = "admin@amlak.com",
                    PasswordHash = PasswordHelper.HashPassword("Admin@123456"),
                    Role = UserRole.Admin,
                    PhoneNumber = "+971500000000",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow
                };

                await _context.Users.AddAsync(adminUser);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Admin account seeded successfully (admin@amlak.com / Admin@123456).");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
