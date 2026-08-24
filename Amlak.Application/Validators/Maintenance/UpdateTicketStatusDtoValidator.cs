using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class UpdateTicketStatusDtoValidator : AbstractValidator<UpdateTicketStatusDto>
{
    public UpdateTicketStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid maintenance status specified.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
