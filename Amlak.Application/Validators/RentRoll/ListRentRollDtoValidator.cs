using FluentValidation;
using Amlak.Application.DTOs.RentRoll;

namespace Amlak.Application.Validators.RentRoll;

public class ListRentRollDtoValidator : AbstractValidator<ListRentRollDto>
{
    public ListRentRollDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThan(0).WithMessage("Page index must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid payment status specified.")
            .When(x => x.Status.HasValue);

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12).WithMessage("Month must be between 1 and 12.")
            .When(x => x.Month.HasValue);

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, 2100).WithMessage("Year must be between 2000 and 2100.")
            .When(x => x.Year.HasValue);
    }
}
