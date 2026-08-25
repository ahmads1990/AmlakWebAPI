using FluentValidation;
using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Validators.Applications;

public class ApproveApplicationDtoValidator : AbstractValidator<ApproveApplicationDto>
{
    public ApproveApplicationDtoValidator()
    {
        RuleFor(x => x.MonthlyRent)
            .GreaterThan(0).When(x => x.MonthlyRent.HasValue)
            .WithMessage("Monthly rent must be greater than zero.");

        RuleFor(x => x.SecurityDeposit)
            .GreaterThanOrEqualTo(0).When(x => x.SecurityDeposit.HasValue)
            .WithMessage("Security deposit cannot be negative.");

        RuleFor(x => x.PaymentDueDay)
            .InclusiveBetween(1, 31).WithMessage("Payment due day must be between 1 and 31.");
    }
}
