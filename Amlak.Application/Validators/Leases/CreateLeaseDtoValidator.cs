using FluentValidation;
using Amlak.Application.DTOs.Leases;

namespace Amlak.Application.Validators.Leases;

public class CreateLeaseDtoValidator : AbstractValidator<CreateLeaseDto>
{
    public CreateLeaseDtoValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Valid Unit ID is required.");

        RuleFor(x => x.TenantId)
            .GreaterThan(0).WithMessage("Valid Tenant ID is required.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .LessThan(x => x.EndDate).WithMessage("Start date must be earlier than end date.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");

        RuleFor(x => x.MonthlyRent)
            .GreaterThan(0).WithMessage("Monthly rent must be greater than zero.");

        RuleFor(x => x.SecurityDeposit)
            .GreaterThanOrEqualTo(0).WithMessage("Security deposit must be non-negative.");

        RuleFor(x => x.PaymentDueDay)
            .InclusiveBetween(1, 31).WithMessage("Payment due day must be between 1 and 31.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid lease status specified.");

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
