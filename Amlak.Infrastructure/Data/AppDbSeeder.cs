using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Helpers;

namespace Amlak.Infrastructure.Data;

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

            await SeedAdminUserAsync();
            await SeedPropertiesAndUnitsAsync();
            await SeedTenantsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task SeedAdminUserAsync()
    {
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

    private async Task SeedPropertiesAndUnitsAsync()
    {
        if (await _context.Properties.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding demo properties and units...");

        var now = DateTime.UtcNow;

        // 1. Sunset Heights (Dubai, UAE - AED)
        var sunsetHeights = new Property
        {
            Name = "Sunset Heights",
            Code = "SUNSET-DXB",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "AED",
            Address = "Downtown Dubai, Sheikh Mohammed bin Rashid Blvd",
            City = "Dubai",
            Country = "United Arab Emirates",
            PostalCode = "00000",
            Description = "Luxury high-rise residential tower in the heart of Downtown Dubai featuring premium amenities, city skyline views, and 24/7 concierge.",
            TotalUnitsCount = 12,
            CreatedDate = now
        };

        await _context.Properties.AddAsync(sunsetHeights);
        await _context.SaveChangesAsync();

        var sunsetUnits = new List<Unit>
        {
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "101", Type = UnitType.Studio, Status = UnitStatus.Occupied, Floor = 1, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 520m, AskingRent = 5500m, Description = "Cozy studio with modern kitchen." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "102", Type = UnitType.Studio, Status = UnitStatus.Occupied, Floor = 1, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 535m, AskingRent = 5600m, Description = "Studio apartment with balcony." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "103", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 1, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 780m, AskingRent = 7800m, Description = "Spacious 1BR facing pool." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "201", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 1, Bathrooms = 2, SizeSqFt = 820m, AskingRent = 8200m, Description = "1BR with guest washroom." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "202", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1150m, AskingRent = 11500m, Description = "Corner 2BR unit with skyline view." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "203", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1200m, AskingRent = 12000m, Description = "2BR apartment with open layout." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "301", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 2, Bathrooms = 3, SizeSqFt = 1280m, AskingRent = 12800m, Description = "Upgraded 2BR with maid room." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "302", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 3, Bathrooms = 3, SizeSqFt = 1650m, AskingRent = 16500m, Description = "Large 3BR family residence." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "303", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 3, Bathrooms = 4, SizeSqFt = 1750m, AskingRent = 17500m, Description = "Executive 3BR with panoramic terrace." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "401", Type = UnitType.OneBedroom, Status = UnitStatus.Turnover, Floor = 4, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 790m, AskingRent = 8000m, Description = "Turnover unit under make-ready repaint and deep clean." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "402", Type = UnitType.TwoBedroom, Status = UnitStatus.Available, Floor = 4, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1200m, AskingRent = 850m, VacantSince = now.AddDays(-21), Description = "Vacant 2BR unit ready for immediate tenant intake." },
            new() { PropertyId = sunsetHeights.Id, UnitNumber = "403", Type = UnitType.Penthouse, Status = UnitStatus.Occupied, Floor = 4, Bedrooms = 4, Bathrooms = 5, SizeSqFt = 3200m, AskingRent = 35000m, Description = "Full-floor Penthouse with private rooftop jacuzzi." }
        };

        await _context.Units.AddRangeAsync(sunsetUnits);

        // 2. Mayfair Court (London, UK - GBP)
        var mayfairCourt = new Property
        {
            Name = "Mayfair Court",
            Code = "MAYFAIR-LDN",
            Type = PropertyType.ResidentialApartments,
            NativeCurrency = "GBP",
            Address = "14 Curzon Street, Mayfair",
            City = "London",
            Country = "United Kingdom",
            PostalCode = "W1J 5HN",
            Description = "Historic boutique Edwardian residential building situated in prime Mayfair, offering classic architecture with modern interiors.",
            TotalUnitsCount = 8,
            CreatedDate = now
        };

        await _context.Properties.AddAsync(mayfairCourt);
        await _context.SaveChangesAsync();

        var mayfairUnits = new List<Unit>
        {
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 1", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 1, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 620m, AskingRent = 2400m, Description = "Charming 1BR flat with garden view." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 2", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 1, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 650m, AskingRent = 2500m, Description = "High-ceiling flat with hardwood floors." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 3", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 980m, AskingRent = 3800m, Description = "Elegant 2BR flat with fireplace." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 4", Type = UnitType.TwoBedroom, Status = UnitStatus.Available, Floor = 2, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1020m, AskingRent = 3950m, VacantSince = now.AddDays(-14), Description = "Vacant flat overlooking Curzon Street." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 5", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 990m, AskingRent = 3900m, Description = "Modernized 2BR residence." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 6", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 3, Bathrooms = 3, SizeSqFt = 1450m, AskingRent = 5400m, Description = "3BR luxury flat with master suite." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 7", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 4, Bedrooms = 3, Bathrooms = 3, SizeSqFt = 1500m, AskingRent = 5600m, Description = "Penthouse flat with skylights." },
            new() { PropertyId = mayfairCourt.Id, UnitNumber = "Flat 8", Type = UnitType.OneBedroom, Status = UnitStatus.UnderMaintenance, Floor = 4, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 580m, AskingRent = 2200m, Description = "Under routine bathroom refurb." }
        };

        await _context.Units.AddRangeAsync(mayfairUnits);

        // 3. Nile Plaza (Cairo, Egypt - USD)
        var nilePlaza = new Property
        {
            Name = "Nile Plaza",
            Code = "NILE-CAI",
            Type = PropertyType.MixedUse,
            NativeCurrency = "USD",
            Address = "Corniche El Nil, Garden City",
            City = "Cairo",
            Country = "Egypt",
            PostalCode = "11511",
            Description = "Prestigious mixed-use landmark development on the banks of the Nile River combining ground-floor retail shops and high-end residential suites.",
            TotalUnitsCount = 12,
            CreatedDate = now
        };

        await _context.Properties.AddAsync(nilePlaza);
        await _context.SaveChangesAsync();

        var nileUnits = new List<Unit>
        {
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Shop G-01", Type = UnitType.RetailShop, Status = UnitStatus.Occupied, Floor = 0, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 1200m, AskingRent = 3500m, Description = "Prime corner coffee shop space." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Shop G-02", Type = UnitType.RetailShop, Status = UnitStatus.Occupied, Floor = 0, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 850m, AskingRent = 2500m, Description = "Retail boutique unit." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Shop G-03", Type = UnitType.RetailShop, Status = UnitStatus.Occupied, Floor = 0, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 920m, AskingRent = 2700m, Description = "Pharmacy & convenience shop." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Shop G-04", Type = UnitType.RetailShop, Status = UnitStatus.Available, Floor = 0, Bedrooms = 0, Bathrooms = 1, SizeSqFt = 1100m, AskingRent = 3200m, VacantSince = now.AddDays(-30), Description = "Available retail outlet on Nile walkway." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 201", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 850m, AskingRent = 1200m, Description = "1BR apartment with river view." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 202", Type = UnitType.OneBedroom, Status = UnitStatus.Occupied, Floor = 2, Bedrooms = 1, Bathrooms = 1, SizeSqFt = 850m, AskingRent = 1200m, Description = "1BR furnished suite." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 301", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1350m, AskingRent = 1900m, Description = "2BR apartment with Nile balcony." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 302", Type = UnitType.TwoBedroom, Status = UnitStatus.Occupied, Floor = 3, Bedrooms = 2, Bathrooms = 2, SizeSqFt = 1350m, AskingRent = 1900m, Description = "2BR luxury residential unit." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 401", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 4, Bedrooms = 3, Bathrooms = 3, SizeSqFt = 1950m, AskingRent = 2800m, Description = "3BR panoramic residence." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 402", Type = UnitType.ThreeBedroom, Status = UnitStatus.Occupied, Floor = 4, Bedrooms = 3, Bathrooms = 3, SizeSqFt = 1950m, AskingRent = 2800m, Description = "3BR executive apartment." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 501", Type = UnitType.Penthouse, Status = UnitStatus.Occupied, Floor = 5, Bedrooms = 4, Bathrooms = 5, SizeSqFt = 3400m, AskingRent = 5000m, Description = "Royal Penthouse overlooking the Nile." },
            new() { PropertyId = nilePlaza.Id, UnitNumber = "Suite 502", Type = UnitType.Penthouse, Status = UnitStatus.Available, Floor = 5, Bedrooms = 4, Bathrooms = 4, SizeSqFt = 3100m, AskingRent = 4500m, VacantSince = now.AddDays(-7), Description = "Vacant Penthouse ready for leasing." }
        };

        await _context.Units.AddRangeAsync(nileUnits);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Demo properties and units seeded successfully.");
    }

    private async Task SeedTenantsAsync()
    {
        if (await _context.Tenants.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding demo tenants...");

        var now = DateTime.UtcNow;

        var tenants = new List<Tenant>
        {
            new()
            {
                FirstName = "Tariq",
                LastName = "Al-Mansoor",
                Email = "tariq.mansoor@example.com",
                PhoneNumber = "+971501234567",
                NationalId = "784-1988-1234567-1",
                DateOfBirth = new DateTime(1988, 5, 14, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Fatima Al-Mansoor",
                EmergencyContactPhone = "+971509988776",
                Status = TenantStatus.Active,
                Notes = "Senior Executive at DIFC financial firm. Excellent credit standing.",
                CreatedDate = now
            },
            new()
            {
                FirstName = "Sarah",
                LastName = "Jenkins",
                Email = "sarah.jenkins@example.co.uk",
                PhoneNumber = "+447911123456",
                NationalId = "UK-99223344",
                DateOfBirth = new DateTime(1992, 11, 23, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Robert Jenkins",
                EmergencyContactPhone = "+447911998877",
                Status = TenantStatus.Active,
                Notes = "Consultant at London healthcare practice.",
                CreatedDate = now
            },
            new()
            {
                FirstName = "Elena",
                LastName = "Rostova",
                Email = "elena.rostova@example.com",
                PhoneNumber = "+971509876543",
                NationalId = "784-1992-7654321-2",
                DateOfBirth = new DateTime(1992, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Dmitri Rostov",
                EmergencyContactPhone = "+971501122334",
                Status = TenantStatus.Active,
                Notes = "Tech entrepreneur in Dubai Internet City.",
                CreatedDate = now
            },
            new()
            {
                FirstName = "Omar",
                LastName = "Hassan",
                Email = "omar.hassan@example.eg",
                PhoneNumber = "+201012345678",
                NationalId = "EGY-29001011234567",
                DateOfBirth = new DateTime(1990, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Nour Hassan",
                EmergencyContactPhone = "+201087654321",
                Status = TenantStatus.Active,
                Notes = "Regional Director at multinational telecommunications company.",
                CreatedDate = now
            },
            new()
            {
                FirstName = "Liam",
                LastName = "Smith",
                Email = "liam.smith@example.co.uk",
                PhoneNumber = "+447922233445",
                NationalId = "UK-11223344",
                DateOfBirth = new DateTime(1995, 8, 30, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Emma Smith",
                EmergencyContactPhone = "+447922998877",
                Status = TenantStatus.Pending,
                Notes = "Prospective applicant under document review for Mayfair flat.",
                CreatedDate = now
            },
            new()
            {
                FirstName = "Jessica",
                LastName = "Taylor",
                Email = "jessica.taylor@example.com",
                PhoneNumber = "+12025550143",
                NationalId = "US-987654321",
                DateOfBirth = new DateTime(1987, 7, 4, 0, 0, 0, DateTimeKind.Utc),
                EmergencyContactName = "Michael Taylor",
                EmergencyContactPhone = "+12025550199",
                Status = TenantStatus.Active,
                Notes = "Diplomatic corps resident at Nile Plaza.",
                CreatedDate = now
            }
        };

        await _context.Tenants.AddRangeAsync(tenants);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Demo tenants seeded successfully.");
    }
}
