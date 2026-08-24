using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class ResolveTicketDtoValidator : AbstractValidator<ResolveTicketDto>
{
    public ResolveTicketDtoValidator()
    {
        RuleFor(x => x.ActualCost)
            .GreaterThanOrEqualTo(0m).WithMessage("Actual cost cannot be negative.");

        RuleFor(x => x.ResolutionNotes)
            .NotEmpty().WithMessage("Resolution notes are required.")
            .MaximumLength(1000).WithMessage("Resolution notes cannot exceed 1000 characters.");
    }
}
