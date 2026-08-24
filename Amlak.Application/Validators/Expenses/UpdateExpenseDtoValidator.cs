using FluentValidation;
using Amlak.Application.DTOs.Expenses;

namespace Amlak.Application.Validators.Expenses;

public class UpdateExpenseDtoValidator : AbstractValidator<UpdateExpenseDto>
{
    public UpdateExpenseDtoValidator()
    {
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
