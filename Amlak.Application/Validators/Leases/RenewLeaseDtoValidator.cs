using FluentValidation;
using Amlak.Application.DTOs.Leases;

namespace Amlak.Application.Validators.Leases;

public class RenewLeaseDtoValidator : AbstractValidator<RenewLeaseDto>
{
    public RenewLeaseDtoValidator()
    {
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .LessThan(x => x.EndDate).WithMessage("Start date must be earlier than end date.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");

        RuleFor(x => x.EscalationPercentage)
            .GreaterThanOrEqualTo(-100).WithMessage("Escalation percentage cannot be less than -100%.")
            .When(x => x.EscalationPercentage.HasValue);

        RuleFor(x => x.NewMonthlyRent)
            .GreaterThan(0).WithMessage("New monthly rent must be greater than zero.")
            .When(x => x.NewMonthlyRent.HasValue);

        RuleFor(x => x.SecurityDeposit)
            .GreaterThanOrEqualTo(0).WithMessage("Security deposit must be non-negative.")
            .When(x => x.SecurityDeposit.HasValue);

        RuleFor(x => x.PaymentDueDay)
            .InclusiveBetween(1, 31).WithMessage("Payment due day must be between 1 and 31.")
            .When(x => x.PaymentDueDay.HasValue);

        RuleFor(x => x.Terms)
            .MaximumLength(2000).WithMessage("Terms cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Terms));

        RuleFor(x => x.DocumentUrl)
            .MaximumLength(500).WithMessage("Document URL cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.DocumentUrl));

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
