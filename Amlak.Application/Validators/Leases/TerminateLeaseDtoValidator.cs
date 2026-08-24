using FluentValidation;
using Amlak.Application.DTOs.Leases;

namespace Amlak.Application.Validators.Leases;

public class TerminateLeaseDtoValidator : AbstractValidator<TerminateLeaseDto>
{
    public TerminateLeaseDtoValidator()
    {
        RuleFor(x => x.TerminationDate)
            .NotEmpty().WithMessage("Termination date is required.");

        RuleFor(x => x.ResultingUnitStatus)
            .IsInEnum().WithMessage("Invalid resulting unit status specified.");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.Reason));
    }
}
