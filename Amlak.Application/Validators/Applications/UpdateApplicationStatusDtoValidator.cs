using FluentValidation;
using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Validators.Applications;

public class UpdateApplicationStatusDtoValidator : AbstractValidator<UpdateApplicationStatusDto>
{
    public UpdateApplicationStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("A valid application status must be provided.");

        RuleFor(x => x.ReviewNotes)
            .MaximumLength(1000).WithMessage("Review notes cannot exceed 1000 characters.");
    }
}
