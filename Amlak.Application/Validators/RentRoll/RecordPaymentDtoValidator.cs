using FluentValidation;
using Amlak.Application.DTOs.RentRoll;

namespace Amlak.Application.Validators.RentRoll;

public class RecordPaymentDtoValidator : AbstractValidator<RecordPaymentDto>
{
    public RecordPaymentDtoValidator()
    {
        RuleFor(x => x.RentPaymentId)
            .GreaterThan(0).WithMessage("Valid Rent Payment ID is required.");

        RuleFor(x => x.PaymentAmount)
            .GreaterThan(0).WithMessage("Payment amount must be greater than zero.");

        RuleFor(x => x.PaymentDate)
            .NotEmpty().WithMessage("Payment date is required.");

        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Invalid payment method specified.");

        RuleFor(x => x.TransactionReference)
            .MaximumLength(100).WithMessage("Transaction reference cannot exceed 100 characters.")
            .When(x => !string.IsNullOrEmpty(x.TransactionReference));

        RuleFor(x => x.ReceiptNumber)
            .MaximumLength(100).WithMessage("Receipt number cannot exceed 100 characters.")
            .When(x => !string.IsNullOrEmpty(x.ReceiptNumber));

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
