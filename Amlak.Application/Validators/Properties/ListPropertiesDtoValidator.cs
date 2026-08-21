using FluentValidation;
using Amlak.Application.DTOs.Properties;

namespace Amlak.Application.Validators.Properties;

public class ListPropertiesDtoValidator : AbstractValidator<ListPropertiesDto>
{
    public ListPropertiesDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThanOrEqualTo(1).WithMessage("Page index must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid property type filter.")
            .When(x => x.Type.HasValue);
    }
}
