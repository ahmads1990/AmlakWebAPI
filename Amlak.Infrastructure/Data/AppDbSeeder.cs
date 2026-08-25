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
            await SeedVendorsAndMaintenanceAsync();
            await SeedOperatingExpensesAsync();
            await SeedCurrencyRatesAsync();
            await SeedRentalApplicationsAsync();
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

    private async Task SeedVendorsAndMaintenanceAsync()
    {
        if (await _context.Vendors.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding demo vendors and maintenance tickets...");

        var now = DateTime.UtcNow;

        // --- Vendors ---
        var apexPlumbing = new Vendor
        {
            CompanyName = "Apex Plumbing & Drainage",
            ContactPerson = "John Miller",
            Email = "john@apexplumbing.ae",
            PhoneNumber = "+971501112233",
            Specialty = VendorSpecialty.Plumbing,
            IsActive = true,
            Rating = 4.8m,
            Notes = "Preferred vendor for all three properties. 24/7 emergency callout available.",
            CreatedDate = now
        };

        var eliteElectric = new Vendor
        {
            CompanyName = "Elite Electrical Services",
            ContactPerson = "Michael Adebayo",
            Email = "m.adebayo@eliteelectric.co.uk",
            PhoneNumber = "+447900112233",
            Specialty = VendorSpecialty.Electrical,
            IsActive = true,
            Rating = 4.6m,
            Notes = "NICEIC registered contractor. Handles PAT testing and full rewires.",
            CreatedDate = now
        };

        var coolingExperts = new Vendor
        {
            CompanyName = "Gulf Cooling Experts",
            ContactPerson = "Samir Al-Rashid",
            Email = "samir@gulfcooling.ae",
            PhoneNumber = "+971554455667",
            Specialty = VendorSpecialty.HVAC,
            IsActive = true,
            Rating = 4.9m,
            Notes = "Exclusive HVAC contractor for Dubai portfolio. Annual PPM contracts in place.",
            CreatedDate = now
        };

        var apexLandscaping = new Vendor
        {
            CompanyName = "Green Spaces Landscaping",
            ContactPerson = "Carlos Mendoza",
            Email = "carlos@greenspaces.eg",
            PhoneNumber = "+201099887766",
            Specialty = VendorSpecialty.Cleaning,
            IsActive = true,
            Rating = 4.2m,
            Notes = "Monthly contract for Nile Plaza grounds maintenance.",
            CreatedDate = now
        };

        await _context.Vendors.AddRangeAsync(apexPlumbing, eliteElectric, coolingExperts, apexLandscaping);
        await _context.SaveChangesAsync();

        // --- Properties & Units for ticket references ---
        var sunsetPenthouse = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "403" && u.Property.Code == "SUNSET-DXB");

        var sunset202 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "202" && u.Property.Code == "SUNSET-DXB");

        var mayfairFlat8 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "Flat 8" && u.Property.Code == "MAYFAIR-LDN");

        var nileShopG04 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "Shop G-04" && u.Property.Code == "NILE-CAI");

        // --- Maintenance Tickets ---
        var tickets = new List<MaintenanceTicket>
        {
            // 1. RESOLVED: Penthouse AC unit fault (cost automatically becomes an expense)
            new()
            {
                PropertyId = sunsetPenthouse.Property.Id,
                UnitId = sunsetPenthouse.Id,
                AssignedVendorId = coolingExperts.Id,
                Title = "Penthouse HVAC Chiller Unit Fault",
                Description = "Main HVAC unit not cooling effectively. Tenant reports temperature not dropping below 28°C.",
                Category = MaintenanceCategory.HVAC,
                Priority = MaintenancePriority.High,
                Status = MaintenanceStatus.Resolved,
                EstimatedCost = 2500m,
                ActualCost = 2200m,
                ScheduledDate = now.AddDays(-12),
                ResolutionDate = now.AddDays(-10),
                ResolutionNotes = "Replaced compressor capacitor and recharged refrigerant gas. System tested and operating within specification.",
                CreatedDate = now.AddDays(-15)
            },
            // 2. RESOLVED: Bathroom leak in Unit 202 (low cost)
            new()
            {
                PropertyId = sunset202.Property.Id,
                UnitId = sunset202.Id,
                AssignedVendorId = apexPlumbing.Id,
                Title = "Under-sink Pipe Leak - Unit 202",
                Description = "Tenant reported steady drip under kitchen sink, water pooling in cabinet.",
                Category = MaintenanceCategory.Plumbing,
                Priority = MaintenancePriority.Medium,
                Status = MaintenanceStatus.Resolved,
                EstimatedCost = 250m,
                ActualCost = 180m,
                ScheduledDate = now.AddDays(-5),
                ResolutionDate = now.AddDays(-4),
                ResolutionNotes = "Replaced compression fitting and drain trap. Tested leak-free. No structural damage.",
                CreatedDate = now.AddDays(-7)
            },
            // 3. IN PROGRESS: Mayfair Flat 8 bathroom refurb (under maintenance unit)
            new()
            {
                PropertyId = mayfairFlat8.Property.Id,
                UnitId = mayfairFlat8.Id,
                AssignedVendorId = eliteElectric.Id,
                Title = "Bathroom Full Refurbishment - Flat 8",
                Description = "Complete bathroom refurb including retiling, new vanity unit, and shower enclosure. Electrical updates for heated towel rail.",
                Category = MaintenanceCategory.Other,
                Priority = MaintenancePriority.Low,
                Status = MaintenanceStatus.InProgress,
                EstimatedCost = 8500m,
                ScheduledDate = now.AddDays(-3),
                Notes = "Anticipated 2-week completion. Unit held off-market during works.",
                CreatedDate = now.AddDays(-10)
            },
            // 4. REPORTED: Emergency - electrical trip at Nile Plaza Shop
            new()
            {
                PropertyId = nileShopG04.Property.Id,
                UnitId = nileShopG04.Id,
                Title = "Electrical Circuit Trip - Shop G-04",
                Description = "Emergency: Main DB fuse tripped and won't reset in vacant unit G-04. Needs inspection before tenant intake.",
                Category = MaintenanceCategory.Electrical,
                Priority = MaintenancePriority.Emergency,
                Status = MaintenanceStatus.Reported,
                CreatedDate = now.AddDays(-1)
            }
        };

        await _context.MaintenanceTickets.AddRangeAsync(tickets);
        await _context.SaveChangesAsync();

        // Automatically create PropertyExpenses for resolved tickets (mirror of the automated pipeline)
        var resolvedTickets = tickets.Where(t => t.Status == MaintenanceStatus.Resolved && t.ActualCost > 0).ToList();
        var expenses = resolvedTickets.Select(ticket => new PropertyExpense
        {
            PropertyId = ticket.PropertyId,
            UnitId = ticket.UnitId,
            MaintenanceTicketId = ticket.Id,
            VendorId = ticket.AssignedVendorId,
            Title = $"Maintenance Work Order: {ticket.Title}",
            Category = ExpenseCategory.MaintenanceRepair,
            Amount = ticket.ActualCost!.Value,
            ExpenseDate = ticket.ResolutionDate!.Value,
            Notes = ticket.ResolutionNotes,
            CreatedDate = now
        }).ToList();

        await _context.Expenses.AddRangeAsync(expenses);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Seeded {VendorCount} vendors, {TicketCount} maintenance tickets, and {ExpenseCount} auto-attributed maintenance expenses.",
            4, tickets.Count, expenses.Count);
    }

    private async Task SeedOperatingExpensesAsync()
    {
        // Skip if expenses already seeded (maintenance seed may have added some)
        if (await _context.Expenses.CountAsync() > 2)
        {
            return;
        }

        _logger.LogInformation("Seeding recurring property operating expenses...");

        var now = DateTime.UtcNow;

        var sunset = await _context.Properties.FirstAsync(p => p.Code == "SUNSET-DXB");
        var mayfair = await _context.Properties.FirstAsync(p => p.Code == "MAYFAIR-LDN");
        var nile = await _context.Properties.FirstAsync(p => p.Code == "NILE-CAI");

        var expenses = new List<PropertyExpense>
        {
            // === Sunset Heights (AED) ===
            new()
            {
                PropertyId = sunset.Id,
                Title = "Building & Contents Insurance – Annual Premium",
                Category = ExpenseCategory.Insurance,
                Amount = 45000m,
                ExpenseDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "Annual policy premium for property and common area contents. Policy #DXB-INS-2026-881.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = sunset.Id,
                Title = "Dubai Land Department – Annual Service Charge",
                Category = ExpenseCategory.PropertyTax,
                Amount = 28000m,
                ExpenseDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "RERA registered annual service charge levy.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = sunset.Id,
                Title = "Property Management Fee – Q1 2026",
                Category = ExpenseCategory.ManagementFee,
                Amount = 8500m,
                ExpenseDate = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "5% of collected Q1 rent. Invoice #PM-Q1-2026.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = sunset.Id,
                Title = "Property Management Fee – Q2 2026",
                Category = ExpenseCategory.ManagementFee,
                Amount = 8500m,
                ExpenseDate = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "5% of collected Q2 rent. Invoice #PM-Q2-2026.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = sunset.Id,
                Title = "HVAC Preventive Maintenance Contract – Jan 2026",
                Category = ExpenseCategory.Utilities,
                Amount = 3200m,
                ExpenseDate = new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "Monthly Gulf Cooling Experts PPM contract payment.",
                CreatedDate = now
            },

            // === Mayfair Court (GBP) ===
            new()
            {
                PropertyId = mayfair.Id,
                Title = "Building Insurance – Annual Premium",
                Category = ExpenseCategory.Insurance,
                Amount = 12000m,
                ExpenseDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "Aviva commercial building policy. Policy #LDN-2026-4452.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = mayfair.Id,
                Title = "Westminster Council – Business Rates Q1",
                Category = ExpenseCategory.PropertyTax,
                Amount = 4800m,
                ExpenseDate = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "Q1 2026 business rates instalment.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = mayfair.Id,
                Title = "Westminster Council – Business Rates Q2",
                Category = ExpenseCategory.PropertyTax,
                Amount = 4800m,
                ExpenseDate = new DateTime(2026, 4, 5, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "Q2 2026 business rates instalment.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = mayfair.Id,
                Title = "Lift & Elevator Annual Service Certificate",
                Category = ExpenseCategory.Utilities,
                Amount = 1850m,
                ExpenseDate = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "LOLER compliance certificate renewal and annual service.",
                CreatedDate = now
            },

            // === Nile Plaza (USD) ===
            new()
            {
                PropertyId = nile.Id,
                Title = "Property Insurance – Annual Premium",
                Category = ExpenseCategory.Insurance,
                Amount = 9500m,
                ExpenseDate = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.BankTransfer,
                Notes = "AXA Egypt comprehensive building & liability insurance.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = nile.Id,
                Title = "Cairo Governorate Property Tax – H1 2026",
                Category = ExpenseCategory.PropertyTax,
                Amount = 6200m,
                ExpenseDate = new DateTime(2026, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.Cash,
                Notes = "First half-year municipal property tax.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = nile.Id,
                Title = "Landscaping & Common Area – July 2026",
                Category = ExpenseCategory.CleaningTurnover,
                Amount = 1400m,
                ExpenseDate = new DateTime(2026, 7, 31, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.Cash,
                Notes = "Monthly payment to Green Spaces Landscaping for grounds maintenance.",
                CreatedDate = now
            },
            new()
            {
                PropertyId = nile.Id,
                Title = "Generator Fuel & Maintenance – August 2026",
                Category = ExpenseCategory.Utilities,
                Amount = 2100m,
                ExpenseDate = new DateTime(2026, 8, 5, 0, 0, 0, DateTimeKind.Utc),
                PaymentMethod = PaymentMethod.Cash,
                Notes = "Emergency backup generator diesel refill and monthly service.",
                CreatedDate = now
            }
        };

        await _context.Expenses.AddRangeAsync(expenses);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} recurring operating expenses across all properties.", expenses.Count);
    }

    private async Task SeedCurrencyRatesAsync()
    {
        if (await _context.CurrencyRates.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding default multi-currency exchange rates to USD base...");

        var now = DateTime.UtcNow;

        var rates = new List<CurrencyRate>
        {
            new() { SourceCurrency = "USD", TargetCurrency = "USD", ExchangeRate = 1.0000m, EffectiveDate = now, Notes = "Base Portfolio Currency" },
            new() { SourceCurrency = "AED", TargetCurrency = "USD", ExchangeRate = 0.2723m, EffectiveDate = now, Notes = "UAE Dirham standard peg rate" },
            new() { SourceCurrency = "GBP", TargetCurrency = "USD", ExchangeRate = 1.2800m, EffectiveDate = now, Notes = "British Pound Sterling" },
            new() { SourceCurrency = "EUR", TargetCurrency = "USD", ExchangeRate = 1.0800m, EffectiveDate = now, Notes = "Euro" },
            new() { SourceCurrency = "SAR", TargetCurrency = "USD", ExchangeRate = 0.2666m, EffectiveDate = now, Notes = "Saudi Riyal" },
            new() { SourceCurrency = "EGP", TargetCurrency = "USD", ExchangeRate = 0.0205m, EffectiveDate = now, Notes = "Egyptian Pound" },
            new() { SourceCurrency = "KWD", TargetCurrency = "USD", ExchangeRate = 3.2600m, EffectiveDate = now, Notes = "Kuwaiti Dinar" },
            new() { SourceCurrency = "QAR", TargetCurrency = "USD", ExchangeRate = 0.2747m, EffectiveDate = now, Notes = "Qatari Riyal" }
        };

        await _context.CurrencyRates.AddRangeAsync(rates);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} currency exchange rates successfully.", rates.Count);
    }

    private async Task SeedRentalApplicationsAsync()
    {
        if (await _context.RentalApplications.AnyAsync())
        {
            return;
        }

        _logger.LogInformation("Seeding demo rental applications...");

        var now = DateTime.UtcNow;

        var sunset402 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "402" && u.Property.Code == "SUNSET-DXB");

        var mayfairFlat4 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "Flat 4" && u.Property.Code == "MAYFAIR-LDN");

        var nileShopG04 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "Shop G-04" && u.Property.Code == "NILE-CAI");

        var nileSuite502 = await _context.Units
            .Include(u => u.Property)
            .FirstAsync(u => u.UnitNumber == "Suite 502" && u.Property.Code == "NILE-CAI");

        var applications = new List<RentalApplication>
        {
            // 1. PENDING: Nour El-Din applying for Sunset Heights 402
            new()
            {
                PropertyId = sunset402.PropertyId,
                UnitId = sunset402.Id,
                ApplicantFirstName = "Nour",
                ApplicantLastName = "El-Din",
                Email = "nour.eldin@example.com",
                PhoneNumber = "+971501234567",
                NationalId = "784-1995-1234567-3",
                EmploymentStatus = EmploymentStatus.Employed,
                EmployerName = "Tech Solutions Dubai",
                JobTitle = "Senior Software Architect",
                AnnualIncome = 180000m,
                PreferredMoveInDate = now.AddDays(14),
                LeaseTermMonths = 12,
                Status = ApplicationStatus.Pending,
                CreatedDate = now.AddDays(-2)
            },
            // 2. UNDER REVIEW: Liam Smith applying for Mayfair Flat 4
            new()
            {
                PropertyId = mayfairFlat4.PropertyId,
                UnitId = mayfairFlat4.Id,
                ApplicantFirstName = "Liam",
                ApplicantLastName = "Smith",
                Email = "liam.smith@example.co.uk",
                PhoneNumber = "+447922233445",
                NationalId = "UK-11223344",
                EmploymentStatus = EmploymentStatus.Employed,
                EmployerName = "Westminster Financial Services",
                JobTitle = "Investment Analyst",
                AnnualIncome = 85000m,
                PreferredMoveInDate = now.AddDays(7),
                LeaseTermMonths = 12,
                Status = ApplicationStatus.UnderReview,
                ReviewNotes = "Credit check references received. Awaiting proof of income bank statement.",
                CreatedDate = now.AddDays(-5)
            },
            // 3. REJECTED: Low credit score applicant for Nile Plaza Shop G-04
            new()
            {
                PropertyId = nileShopG04.PropertyId,
                UnitId = nileShopG04.Id,
                ApplicantFirstName = "Hassan",
                ApplicantLastName = "Mahmoud",
                Email = "hassan.m@example.eg",
                PhoneNumber = "+201011223344",
                NationalId = "EGY-28501011234567",
                EmploymentStatus = EmploymentStatus.BusinessOwner,
                EmployerName = "Cairo Retail Startups",
                AnnualIncome = 35000m,
                PreferredMoveInDate = now.AddDays(30),
                LeaseTermMonths = 24,
                Status = ApplicationStatus.Rejected,
                RejectionReason = "High risk debt ratio and insufficient business trade license capital guarantee.",
                ReviewNotes = "Applicant notified via official rejection letter.",
                ReviewedDate = now.AddDays(-1),
                CreatedDate = now.AddDays(-6)
            },
            // 4. PENDING: High-earning diplomat applying for Nile Penthouse 502
            new()
            {
                PropertyId = nileSuite502.PropertyId,
                UnitId = nileSuite502.Id,
                ApplicantFirstName = "Antoine",
                ApplicantLastName = "Dupont",
                Email = "antoine.dupont@example.fr",
                PhoneNumber = "+201088776655",
                NationalId = "FRA-99887766",
                EmploymentStatus = EmploymentStatus.Employed,
                EmployerName = "French Embassy in Cairo",
                JobTitle = "Diplomatic Officer",
                AnnualIncome = 120000m,
                PreferredMoveInDate = now.AddDays(10),
                LeaseTermMonths = 12,
                Status = ApplicationStatus.Pending,
                CreatedDate = now.AddHours(-12)
            }
        };

        await _context.RentalApplications.AddRangeAsync(applications);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} demo rental applications successfully.", applications.Count);
    }
}
