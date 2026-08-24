using FluentValidation;
using Amlak.Application.DTOs.Tenants;

namespace Amlak.Application.Validators.Tenants;

public class ListTenantsDtoValidator : AbstractValidator<ListTenantsDto>
{
    public ListTenantsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid tenant status specified.")
            .When(x => x.Status.HasValue);
    }
}
