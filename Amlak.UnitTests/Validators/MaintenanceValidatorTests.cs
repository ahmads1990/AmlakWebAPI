using FluentAssertions;
using Amlak.Application.DTOs.Maintenance;
using Amlak.Application.Validators.Maintenance;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class MaintenanceValidatorTests
{
    private readonly CreateMaintenanceTicketDtoValidator _createValidator = new();
    private readonly UpdateMaintenanceTicketDtoValidator _updateValidator = new();
    private readonly AssignVendorDtoValidator _assignValidator = new();
    private readonly ResolveTicketDtoValidator _resolveValidator = new();
    private readonly ListMaintenanceTicketsDtoValidator _listValidator = new();

    [Fact]
    public void CreateTicket_WithValidData_ShouldPassValidation()
    {
        var dto = new CreateMaintenanceTicketDto
        {
            Title = "Burst Pipe in Master Bathroom",
            Description = "Water leaking heavily from the main shutoff valve under the sink.",
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Emergency,
            PropertyId = 1,
            UnitId = 2,
            TenantId = 3,
            EstimatedCost = 250m
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Description text", 1)] // Empty Title
    [InlineData("Title", "", 1)]            // Empty Description
    [InlineData("Title", "Description", 0)] // Invalid PropertyId
    public void CreateTicket_WithInvalidFields_ShouldFailValidation(
        string title, string description, int propertyId)
    {
        var dto = new CreateMaintenanceTicketDto
        {
            Title = title,
            Description = description,
            PropertyId = propertyId,
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.High
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void CreateTicket_WithNegativeCost_ShouldFailValidation()
    {
        var dto = new CreateMaintenanceTicketDto
        {
            Title = "Fix AC Unit",
            Description = "AC blowing warm air",
            Category = MaintenanceCategory.HVAC,
            Priority = MaintenancePriority.Medium,
            PropertyId = 1,
            EstimatedCost = -50m
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EstimatedCost");
    }

    [Fact]
    public void AssignVendor_WithValidData_ShouldPassValidation()
    {
        var dto = new AssignVendorDto
        {
            VendorId = 5,
            EstimatedCost = 300m,
            Notes = "Technician dispatched for morning slot"
        };

        var result = _assignValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void AssignVendor_WithZeroVendorId_ShouldFailValidation()
    {
        var dto = new AssignVendorDto
        {
            VendorId = 0
        };

        var result = _assignValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "VendorId");
    }

    [Fact]
    public void ResolveTicket_WithValidData_ShouldPassValidation()
    {
        var dto = new ResolveTicketDto
        {
            ActualCost = 280m,
            ResolutionNotes = "Replaced master valve and resealed fitting. Tested successfully."
        };

        var result = _resolveValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(-10, "Fixed the leak")] // Negative cost
    [InlineData(100, "")]               // Empty notes
    public void ResolveTicket_WithInvalidData_ShouldFailValidation(decimal cost, string notes)
    {
        var dto = new ResolveTicketDto
        {
            ActualCost = cost,
            ResolutionNotes = notes
        };

        var result = _resolveValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void ListMaintenanceTickets_WithValidData_ShouldPassValidation()
    {
        var dto = new ListMaintenanceTicketsDto
        {
            PageIndex = 1,
            PageSize = 20,
            PropertyId = 1,
            Category = MaintenanceCategory.Plumbing,
            Priority = MaintenancePriority.Emergency,
            Status = MaintenanceStatus.Reported
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }
}
