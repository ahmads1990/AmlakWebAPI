using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Infrastructure.Configurations;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Helpers;
using Amlak.Infrastructure.Services;

namespace Amlak.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind JwtConfig
        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.SectionName));
        var jwtConfig = configuration.GetSection(JwtConfig.SectionName).Get<JwtConfig>() ?? new JwtConfig();

        // Database Configuration
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", AppDbContext.Schema);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            }));

        services.AddScoped<AppDbSeeder>();

        // HTTP Context Accessor
        services.AddHttpContextAccessor();

        // Security, User & Domain Services
        services.AddScoped<ITokenHelper, TokenHelper>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IUnitService, UnitService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<ILeaseService, LeaseService>();
        services.AddScoped<IRentRollService, RentRollService>();
        services.AddScoped<IVendorService, VendorService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<ICurrencyService, CurrencyService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IApplicationService, ApplicationService>();

        // JWT Authentication
        var secretKeyBytes = Encoding.UTF8.GetBytes(jwtConfig.SecretKey);
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtConfig.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtConfig.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(secretKeyBytes),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        // Authorization Policies
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Constants.Policies.RequireAdmin, policy =>
                policy.RequireRole(Constants.Roles.Admin));

            options.AddPolicy(Constants.Policies.RequireManagerOrAdmin, policy =>
                policy.RequireRole(Constants.Roles.Admin, Constants.Roles.PropertyManager));

            options.AddPolicy(Constants.Policies.RequireLandlordOrManagerOrAdmin, policy =>
                policy.RequireRole(Constants.Roles.Admin, Constants.Roles.PropertyManager, Constants.Roles.Landlord));
        });

        return services;
    }
}
