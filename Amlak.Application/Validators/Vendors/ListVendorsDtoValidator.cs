using FluentValidation;
using Amlak.Application.DTOs.Vendors;

namespace Amlak.Application.Validators.Vendors;

public class ListVendorsDtoValidator : AbstractValidator<ListVendorsDto>
{
    public ListVendorsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Specialty)
            .IsInEnum().WithMessage("Invalid vendor specialty specified.")
            .When(x => x.Specialty.HasValue);

        RuleFor(x => x.MinRating)
            .InclusiveBetween(1.0m, 5.0m).WithMessage("Minimum rating must be between 1.0 and 5.0.")
            .When(x => x.MinRating.HasValue);
    }
}
