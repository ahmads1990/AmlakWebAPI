using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Amlak.Application;
using Amlak.Application.Common.Config;
using Amlak.Application.DTOs.Tenants;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Services;
using Xunit;

namespace Amlak.UnitTests.Services;

public class TenantServiceTests
{
    private readonly ILogger<TenantService> _logger = Substitute.For<ILogger<TenantService>>();
    private readonly ICurrentUserService _currentUserService = Substitute.For<ICurrentUserService>();

    public TenantServiceTests()
    {
        MappingConfig.ConfigureMappings();
        _currentUserService.UserId.Returns(1);
    }

    private AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options, _currentUserService);
    }

    [Fact]
    public async Task CreateTenant_ValidData_ShouldCreateTenantSuccessfully()
    {
        using var context = CreateDbContext();
        var service = new TenantService(context, _logger);

        var dto = new CreateTenantDto
        {
            FirstName = "Tariq",
            LastName = "Al-Mansoor",
            Email = "tariq@example.com",
            PhoneNumber = "+971501234567",
            NationalId = "784-1988-1234567-1",
            Status = TenantStatus.Active,
            Notes = "VIP tenant"
        };

        var (result, tenantId) = await service.CreateTenantAsync(dto);

        result.Should().Be(TenantOperationResult.Success);
        tenantId.Should().BeGreaterThan(0);

        var created = await context.Tenants.FindAsync(tenantId);
        created.Should().NotBeNull();
        created!.FirstName.Should().Be("Tariq");
        created.Email.Should().Be("tariq@example.com");
    }

    [Fact]
    public async Task CreateTenant_DuplicateEmail_ShouldReturnDuplicateEmail()
    {
        using var context = CreateDbContext();
        context.Tenants.Add(new Tenant
        {
            FirstName = "Existing",
            LastName = "User",
            Email = "duplicate@example.com",
            PhoneNumber = "+123456",
            NationalId = "ID001"
        });
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var dto = new CreateTenantDto
        {
            FirstName = "New",
            LastName = "User",
            Email = "DUPLICATE@example.com",
            PhoneNumber = "+987654",
            NationalId = "ID002"
        };

        var (result, id) = await service.CreateTenantAsync(dto);

        result.Should().Be(TenantOperationResult.DuplicateEmail);
        id.Should().Be(0);
    }

    [Fact]
    public async Task CreateTenant_DuplicateNationalId_ShouldReturnDuplicateNationalId()
    {
        using var context = CreateDbContext();
        context.Tenants.Add(new Tenant
        {
            FirstName = "Existing",
            LastName = "User",
            Email = "first@example.com",
            PhoneNumber = "+123456",
            NationalId = "NAT-12345"
        });
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var dto = new CreateTenantDto
        {
            FirstName = "New",
            LastName = "User",
            Email = "second@example.com",
            PhoneNumber = "+987654",
            NationalId = "nat-12345"
        };

        var (result, id) = await service.CreateTenantAsync(dto);

        result.Should().Be(TenantOperationResult.DuplicateNationalId);
        id.Should().Be(0);
    }

    [Fact]
    public async Task GetTenantById_ExistingId_ShouldReturnTenant()
    {
        using var context = CreateDbContext();
        var tenant = new Tenant
        {
            FirstName = "Sarah",
            LastName = "Jenkins",
            Email = "sarah@example.com",
            PhoneNumber = "+447911123456",
            NationalId = "UK-998877",
            Status = TenantStatus.Active
        };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var (result, data) = await service.GetTenantByIdAsync(tenant.Id);

        result.Should().Be(TenantOperationResult.Success);
        data.Should().NotBeNull();
        data!.FullName.Should().Be("Sarah Jenkins");
        data.Email.Should().Be("sarah@example.com");
    }

    [Fact]
    public async Task GetTenantById_NonExistentId_ShouldReturnNotFound()
    {
        using var context = CreateDbContext();
        var service = new TenantService(context, _logger);

        var (result, data) = await service.GetTenantByIdAsync(999);

        result.Should().Be(TenantOperationResult.NotFound);
        data.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTenant_ValidData_ShouldUpdateTenantSuccessfully()
    {
        using var context = CreateDbContext();
        var tenant = new Tenant
        {
            FirstName = "OldName",
            LastName = "OldLastName",
            Email = "old@example.com",
            PhoneNumber = "+123",
            NationalId = "OLD-ID"
        };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var updateDto = new UpdateTenantDto
        {
            FirstName = "NewName",
            LastName = "NewLastName",
            Email = "new@example.com",
            PhoneNumber = "+456",
            NationalId = "NEW-ID",
            Status = TenantStatus.Active
        };

        var result = await service.UpdateTenantAsync(tenant.Id, updateDto);

        result.Should().Be(TenantOperationResult.Success);

        var updated = await context.Tenants.FindAsync(tenant.Id);
        updated!.FirstName.Should().Be("NewName");
        updated.Email.Should().Be("new@example.com");
    }

    [Fact]
    public async Task DeleteTenant_ExistingId_ShouldSoftDeleteTenant()
    {
        using var context = CreateDbContext();
        var tenant = new Tenant
        {
            FirstName = "DeleteMe",
            LastName = "Tenant",
            Email = "delete@example.com",
            PhoneNumber = "+123",
            NationalId = "DEL-001"
        };
        context.Tenants.Add(tenant);
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var result = await service.DeleteTenantAsync(tenant.Id);

        result.Should().Be(TenantOperationResult.Success);

        var active = await context.Tenants.FirstOrDefaultAsync(t => t.Id == tenant.Id);
        active.Should().BeNull();
    }

    [Fact]
    public async Task GetTenants_FilterBySearchTerm_ShouldReturnMatchingTenants()
    {
        using var context = CreateDbContext();
        context.Tenants.AddRange(
            new Tenant { FirstName = "Alice", LastName = "Smith", Email = "alice@example.com", PhoneNumber = "111", NationalId = "ID1" },
            new Tenant { FirstName = "Bob", LastName = "Jones", Email = "bob@example.com", PhoneNumber = "222", NationalId = "ID2" },
            new Tenant { FirstName = "Charlie", LastName = "Brown", Email = "charlie@example.com", PhoneNumber = "333", NationalId = "ID3" }
        );
        await context.SaveChangesAsync();

        var service = new TenantService(context, _logger);

        var listDto = new ListTenantsDto
        {
            SearchTerm = "Jones"
        };

        var (data, totalCount) = await service.GetTenantsAsync(listDto);

        totalCount.Should().Be(1);
        data.Should().ContainSingle(t => t.LastName == "Jones");
    }
}
