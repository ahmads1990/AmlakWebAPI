using FluentValidation;
using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Validators.Applications;

public class RejectApplicationDtoValidator : AbstractValidator<RejectApplicationDto>
{
    public RejectApplicationDtoValidator()
    {
        RuleFor(x => x.RejectionReason)
            .NotEmpty().WithMessage("Rejection reason is required.")
            .MaximumLength(500).WithMessage("Rejection reason cannot exceed 500 characters.");
    }
}
