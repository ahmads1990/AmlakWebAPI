using FluentValidation;
using Amlak.Application.DTOs.Maintenance;

namespace Amlak.Application.Validators.Maintenance;

public class AssignVendorDtoValidator : AbstractValidator<AssignVendorDto>
{
    public AssignVendorDtoValidator()
    {
        RuleFor(x => x.VendorId)
            .GreaterThan(0).WithMessage("Valid vendor ID is required.");

        RuleFor(x => x.EstimatedCost)
            .GreaterThanOrEqualTo(0m).WithMessage("Estimated cost cannot be negative.")
            .When(x => x.EstimatedCost.HasValue);
    }
}
