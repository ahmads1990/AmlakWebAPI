using FluentValidation;
using Amlak.Application.DTOs.Expenses;

namespace Amlak.Application.Validators.Expenses;

public class CreateExpenseDtoValidator : AbstractValidator<CreateExpenseDto>
{
    public CreateExpenseDtoValidator()
    {
        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("Valid property ID is required.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Unit ID must be greater than 0.")
            .When(x => x.UnitId.HasValue);

        RuleFor(x => x.VendorId)
            .GreaterThan(0).WithMessage("Vendor ID must be greater than 0.")
            .When(x => x.VendorId.HasValue);

        RuleFor(x => x.MaintenanceTicketId)
            .GreaterThan(0).WithMessage("Maintenance ticket ID must be greater than 0.")
            .When(x => x.MaintenanceTicketId.HasValue);

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Expense title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid expense category specified.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m).WithMessage("Expense amount must be greater than zero.");

        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Invalid payment method specified.")
            .When(x => x.PaymentMethod.HasValue);

        RuleFor(x => x.ReceiptUrl)
            .MaximumLength(500).WithMessage("Receipt URL cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.ReceiptUrl));

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
