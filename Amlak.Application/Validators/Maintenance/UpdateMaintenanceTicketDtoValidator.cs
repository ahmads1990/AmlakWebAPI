using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class UpdateMaintenanceTicketDtoValidator : AbstractValidator<UpdateMaintenanceTicketDto>
{
    public UpdateMaintenanceTicketDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Ticket title is required.")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Ticket description is required.")
            .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Invalid maintenance category specified.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Invalid maintenance priority specified.");

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0m).WithMessage("Estimated cost cannot be negative.")
            .When(x => x.EstimatedCost.HasValue);
    }
}
