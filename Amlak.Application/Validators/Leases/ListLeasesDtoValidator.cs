using FluentValidation;
using Amlak.Application.DTOs.Leases;

namespace Amlak.Application.Validators.Leases;

public class ListLeasesDtoValidator : AbstractValidator<ListLeasesDto>
{
    public ListLeasesDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid lease status specified.")
            .When(x => x.Status.HasValue);
    }
}
