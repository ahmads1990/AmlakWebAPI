using FluentValidation;
using Amlak.Application.DTOs.Units;

namespace Amlak.Application.Validators.Units;

public class UnitStatusUpdateDtoValidator : AbstractValidator<UnitStatusUpdateDto>
{
    public UnitStatusUpdateDtoValidator()
    {
        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("Valid Unit ID is required.");

        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("Invalid unit status specified.");

        RuleFor(x => x.ReasonNotes)
            .MaximumLength(500).WithMessage("Reason notes cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.ReasonNotes));
    }
}
