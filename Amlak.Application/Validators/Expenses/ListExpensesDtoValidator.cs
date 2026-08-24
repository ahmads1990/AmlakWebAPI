using FluentValidation;
using Amlak.Application.DTOs.Expenses;

namespace Amlak.Application.Validators.Expenses;

public class ListExpensesDtoValidator : AbstractValidator<ListExpensesDto>
{
    public ListExpensesDtoValidator()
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

        RuleFor(x => x.VendorId)
            .GreaterThan(0).WithMessage("Vendor ID must be greater than 0.")
            .When(x => x.VendorId.HasValue);

        RuleFor(x => x.MaintenanceTicketId)
            .GreaterThan(0).WithMessage("Maintenance ticket ID must be greater than 0.")
            .When(x => x.MaintenanceTicketId.HasValue);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid expense category specified.")
            .When(x => x.Category.HasValue);
    }
}
