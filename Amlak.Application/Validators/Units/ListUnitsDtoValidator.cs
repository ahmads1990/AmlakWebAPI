using FluentValidation;
using Amlak.Application.DTOs.Units;

namespace Amlak.Application.Validators.Units;

public class ListUnitsDtoValidator : AbstractValidator<ListUnitsDto>
{
    public ListUnitsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThanOrEqualTo(1).WithMessage("Page index must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("Property ID must be positive.")
            .When(x => x.PropertyId.HasValue);

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid unit status filter.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid unit type filter.")
            .When(x => x.Type.HasValue);

        RuleFor(x => x.MinRent)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum rent must be non-negative.")
            .When(x => x.MinRent.HasValue);

        RuleFor(x => x.MaxRent)
            .GreaterThanOrEqualTo(x => x.MinRent ?? 0).WithMessage("Maximum rent must be greater than or equal to minimum rent.")
            .When(x => x.MaxRent.HasValue);
    }
}
