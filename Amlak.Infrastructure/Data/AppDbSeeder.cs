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
            await SeedLeasesAndRentRollAsync();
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

    private async Task SeedLeasesAndRentRollAsync()
    {
        if (await _context.Leases.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding demo leases and rent roll payment schedules...");

        var tariq = await _context.Tenants.FirstAsync(t => t.Email == "tariq.mansoor@example.com");
        var elena = await _context.Tenants.FirstAsync(t => t.Email == "elena.rostova@example.com");
        var sarah = await _context.Tenants.FirstAsync(t => t.Email == "sarah.jenkins@example.co.uk");
        var omar = await _context.Tenants.FirstAsync(t => t.Email == "omar.hassan@example.eg");
        var jessica = await _context.Tenants.FirstAsync(t => t.Email == "jessica.taylor@example.com");

        var sunsetPenthouse = await _context.Units.FirstAsync(u => u.UnitNumber == "403" && u.Property.Code == "SUNSET-DXB");
        var sunset202 = await _context.Units.FirstAsync(u => u.UnitNumber == "202" && u.Property.Code == "SUNSET-DXB");
        var mayfairFlat1 = await _context.Units.FirstAsync(u => u.UnitNumber == "Flat 1" && u.Property.Code == "MAYFAIR-LDN");
        var nileSuite501 = await _context.Units.FirstAsync(u => u.UnitNumber == "Suite 501" && u.Property.Code == "NILE-CAI");
        var nileShopG01 = await _context.Units.FirstAsync(u => u.UnitNumber == "Shop G-01" && u.Property.Code == "NILE-CAI");

        var leases = new List<Lease>
        {
            // 1. Tariq: Sunset Heights Penthouse 403 (35,000 AED/mo)
            new()
            {
                UnitId = sunsetPenthouse.Id,
                TenantId = tariq.Id,
                StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MonthlyRent = 35000m,
                SecurityDeposit = 35000m,
                PaymentDueDay = 1,
                Status = LeaseStatus.Active,
                Terms = "12-month corporate residential tenancy agreement. Includes 2 allocated parking bays."
            },
            // 2. Elena: Sunset Heights Unit 202 (11,500 AED/mo)
            new()
            {
                UnitId = sunset202.Id,
                TenantId = elena.Id,
                StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MonthlyRent = 11500m,
                SecurityDeposit = 11500m,
                PaymentDueDay = 1,
                Status = LeaseStatus.Active,
                Terms = "Annual residential lease. Utilities tenant responsibility."
            },
            // 3. Sarah: Mayfair Court Flat 1 (2,400 GBP/mo)
            new()
            {
                UnitId = mayfairFlat1.Id,
                TenantId = sarah.Id,
                StartDate = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 8, 31, 0, 0, 0, DateTimeKind.Utc),
                MonthlyRent = 2400m,
                SecurityDeposit = 2400m,
                PaymentDueDay = 1,
                Status = LeaseStatus.Active,
                Terms = "Assured Shorthold Tenancy (AST). 12-month fixed term."
            },
            // 4. Omar: Nile Plaza Suite 501 (5,000 USD/mo)
            new()
            {
                UnitId = nileSuite501.Id,
                TenantId = omar.Id,
                StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                MonthlyRent = 5000m,
                SecurityDeposit = 5000m,
                PaymentDueDay = 1,
                Status = LeaseStatus.Active,
                Terms = "High-floor Nile view executive residential lease."
            },
            // 5. Jessica: Nile Plaza Shop G-01 (3,500 USD/mo)
            new()
            {
                UnitId = nileShopG01.Id,
                TenantId = jessica.Id,
                StartDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2027, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                MonthlyRent = 3500m,
                SecurityDeposit = 7000m,
                PaymentDueDay = 1,
                Status = LeaseStatus.Active,
                Terms = "Commercial retail tenancy lease for specialty coffee venue."
            }
        };

        await _context.Leases.AddRangeAsync(leases);
        await _context.SaveChangesAsync();

        // Generate payment schedules for all seeded leases
        var rentPayments = new List<RentPayment>();
        foreach (var lease in leases)
        {
            var cur = new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1);
            var endLimit = new DateTime(lease.EndDate.Year, lease.EndDate.Month, 1);

            while (cur <= endLimit)
            {
                var pStart = cur == new DateTime(lease.StartDate.Year, lease.StartDate.Month, 1)
                    ? lease.StartDate
                    : cur;

                var daysInMo = DateTime.DaysInMonth(cur.Year, cur.Month);
                var endOfMo = new DateTime(cur.Year, cur.Month, daysInMo);
                var pEnd = endOfMo > lease.EndDate ? lease.EndDate : endOfMo;
                var dueDate = new DateTime(cur.Year, cur.Month, Math.Min(lease.PaymentDueDay, daysInMo));

                // Historical past payments (prior to 2026-08)
                if (dueDate < new DateTime(2026, 8, 1))
                {
                    rentPayments.Add(new RentPayment
                    {
                        LeaseId = lease.Id,
                        BillingPeriodStart = pStart,
                        BillingPeriodEnd = pEnd,
                        DueDate = dueDate,
                        ExpectedAmount = lease.MonthlyRent,
                        PaidAmount = lease.MonthlyRent,
                        Balance = 0m,
                        PaymentDate = dueDate.AddDays(1),
                        Status = RentPaymentStatus.Paid,
                        PaymentMethod = PaymentMethod.BankTransfer,
                        TransactionReference = $"TXN-{lease.Id}-{cur:yyyyMM}",
                        ReceiptNumber = $"REC-{lease.Id:D4}-{cur:yyyyMM}"
                    });
                }
                // Current month (2026-08)
                else if (cur.Year == 2026 && cur.Month == 8)
                {
                    // Tariq, Omar, Jessica paid on time
                    if (lease.TenantId == tariq.Id || lease.TenantId == omar.Id || lease.TenantId == jessica.Id)
                    {
                        rentPayments.Add(new RentPayment
                        {
                            LeaseId = lease.Id,
                            BillingPeriodStart = pStart,
                            BillingPeriodEnd = pEnd,
                            DueDate = dueDate,
                            ExpectedAmount = lease.MonthlyRent,
                            PaidAmount = lease.MonthlyRent,
                            Balance = 0m,
                            PaymentDate = dueDate,
                            Status = RentPaymentStatus.Paid,
                            PaymentMethod = PaymentMethod.BankTransfer,
                            TransactionReference = $"TXN-{lease.Id}-202608",
                            ReceiptNumber = $"REC-{lease.Id:D4}-202608"
                        });
                    }
                    // Elena partially paid
                    else if (lease.TenantId == elena.Id)
                    {
                        rentPayments.Add(new RentPayment
                        {
                            LeaseId = lease.Id,
                            BillingPeriodStart = pStart,
                            BillingPeriodEnd = pEnd,
                            DueDate = dueDate,
                            ExpectedAmount = lease.MonthlyRent,
                            PaidAmount = 6000m,
                            Balance = lease.MonthlyRent - 6000m,
                            PaymentDate = dueDate.AddDays(2),
                            Status = RentPaymentStatus.PartiallyPaid,
                            PaymentMethod = PaymentMethod.CreditCard,
                            TransactionReference = $"CC-{lease.Id}-202608",
                            ReceiptNumber = $"REC-{lease.Id:D4}-202608-PART"
                        });
                    }
                    // Sarah overdue
                    else
                    {
                        rentPayments.Add(new RentPayment
                        {
                            LeaseId = lease.Id,
                            BillingPeriodStart = pStart,
                            BillingPeriodEnd = pEnd,
                            DueDate = dueDate,
                            ExpectedAmount = lease.MonthlyRent,
                            PaidAmount = 0m,
                            Balance = lease.MonthlyRent,
                            Status = RentPaymentStatus.Overdue,
                            Notes = "Payment overdue - reminder notice sent"
                        });
                    }
                }
                // Future months
                else
                {
                    rentPayments.Add(new RentPayment
                    {
                        LeaseId = lease.Id,
                        BillingPeriodStart = pStart,
                        BillingPeriodEnd = pEnd,
                        DueDate = dueDate,
                        ExpectedAmount = lease.MonthlyRent,
                        PaidAmount = 0m,
                        Balance = lease.MonthlyRent,
                        Status = RentPaymentStatus.Pending
                    });
                }

                cur = cur.AddMonths(1);
            }
        }

        await _context.RentPayments.AddRangeAsync(rentPayments);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Demo leases and rent roll records seeded successfully.");
    }
}
