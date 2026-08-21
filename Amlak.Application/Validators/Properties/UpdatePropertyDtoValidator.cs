using FluentValidation;
using Amlak.Application.DTOs.Properties;

namespace Amlak.Application.Validators.Properties;

public class UpdatePropertyDtoValidator : AbstractValidator<UpdatePropertyDto>
{
    public UpdatePropertyDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid Property ID is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Property name is required.")
            .MaximumLength(150).WithMessage("Property name cannot exceed 150 characters.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Property code is required.")
            .MaximumLength(50).WithMessage("Property code cannot exceed 50 characters.")
            .Matches("^[A-Z0-9_-]+$").WithMessage("Property code can only contain uppercase letters, numbers, hyphens, and underscores.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid property type specified.");

        RuleFor(x => x.NativeCurrency)
            .NotEmpty().WithMessage("Native currency is required.")
            .Length(3).WithMessage("Currency code must be exactly 3 characters (e.g. USD, AED, GBP).");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(250).WithMessage("Address cannot exceed 250 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.Country)
            .NotEmpty().WithMessage("Country is required.")
            .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");

        RuleFor(x => x.PostalCode)
            .MaximumLength(20).WithMessage("Postal code cannot exceed 20 characters.")
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("Image URL cannot exceed 500 characters.")
            .When(x => !string.IsNullOrEmpty(x.ImageUrl));
    }
}
