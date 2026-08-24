using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class CreateMaintenanceTicketDtoValidator : AbstractValidator<CreateMaintenanceTicketDto>
{
    public CreateMaintenanceTicketDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Ticket title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Ticket description is required.")
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid maintenance category specified.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid maintenance priority specified.");

        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("Valid property ID is required.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Unit ID must be greater than 0.")
            .When(x => x.UnitId.HasValue);

        RuleFor(x => x.TenantId)
            .GreaterThan(0).WithMessage("Tenant ID must be greater than 0.")
            .When(x => x.TenantId.HasValue);

        RuleFor(x => x.AssignedVendorId)
            .GreaterThan(0).WithMessage("Assigned vendor ID must be greater than 0.")
            .When(x => x.AssignedVendorId.HasValue);

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0m).WithMessage("Estimated cost cannot be negative.")
            .When(x => x.EstimatedCost.HasValue);
    }
}
