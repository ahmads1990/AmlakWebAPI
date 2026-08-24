using FluentValidation;
using Amlak.Application.DTOs.Units;

namespace Amlak.Application.Validators.Units;

public class UpdateUnitDtoValidator : AbstractValidator<UpdateUnitDto>
{
    public UpdateUnitDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Unit ID is required.");

        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("Valid Property ID is required.");

        RuleFor(x => x.UnitNumber)
            .NotEmpty().WithMessage("Unit number is required.")
            .MaximumLength(50).WithMessage("Unit number cannot exceed 50 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid unit type specified.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid unit status specified.");

        RuleFor(x => x.Floor)
            .InclusiveBetween(-5, 200).WithMessage("Floor must be between -5 and 200.");

        RuleFor(x => x.SizeSqFt)
            .GreaterThanOrEqualTo(0).WithMessage("Size must be non-negative.");

        RuleFor(x => x.Bedrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Bedrooms must be non-negative.");

        RuleFor(x => x.Bathrooms)
            .GreaterThanOrEqualTo(0).WithMessage("Bathrooms must be non-negative.");

        RuleFor(x => x.AskingRent)
            .GreaterThan(0).WithMessage("Asking rent must be greater than zero.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Amenities)
            .MaximumLength(1000).WithMessage("Amenities cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Amenities));

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("Image URL cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.ImageUrl));
    }
}
