using FluentValidation;
using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Validators.Applications;

public class ListApplicationsDtoValidator : AbstractValidator<ListApplicationsDto>
{
    public ListApplicationsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than zero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
    }
}
