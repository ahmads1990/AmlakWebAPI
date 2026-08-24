using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class ListMaintenanceTicketsDtoValidator : AbstractValidator<ListMaintenanceTicketsDto>
{
    public ListMaintenanceTicketsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("Property ID must be greater than 0.")
            .When(x => x.PropertyId.HasValue);

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Unit ID must be greater than 0.")
            .When(x => x.UnitId.HasValue);

        RuleFor(x => x.TenantId)
            .GreaterThan(0).WithMessage("Tenant ID must be greater than 0.")
            .When(x => x.TenantId.HasValue);

        RuleFor(x => x.VendorId)
            .GreaterThan(0).WithMessage("Vendor ID must be greater than 0.")
            .When(x => x.VendorId.HasValue);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid category specified.")
            .When(x => x.Category.HasValue);

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid priority specified.")
            .When(x => x.Priority.HasValue);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status specified.")
            .When(x => x.Status.HasValue);
    }
}
