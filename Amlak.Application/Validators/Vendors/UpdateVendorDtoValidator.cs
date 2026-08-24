using FluentValidation;
using Amlak.Application.DTOs.Vendors;

namespace Amlak.Application.Validators.Vendors;

public class UpdateVendorDtoValidator : AbstractValidator<UpdateVendorDto>
{
    public UpdateVendorDtoValidator()
    {
        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Company name is required.")
            .MaximumLength(200).WithMessage("Company name cannot exceed 200 characters.");

        RuleFor(x => x.ContactPerson)
            .NotEmpty().WithMessage("Contact person name is required.")
            .MaximumLength(100).WithMessage("Contact person name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(200).WithMessage("Email cannot exceed 200 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(50).WithMessage("Phone number cannot exceed 50 characters.");

        RuleFor(x => x.Specialty)
            .IsInEnum().WithMessage("Invalid vendor specialty specified.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1.0m, 5.0m).WithMessage("Rating must be between 1.0 and 5.0.");

        RuleFor(x => x.Address)
            .MaximumLength(300).WithMessage("Address cannot exceed 300 characters.")
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.TaxNumber)
            .MaximumLength(50).WithMessage("Tax registration number cannot exceed 50 characters.")
            .When(x => !string.IsNullOrEmpty(x.TaxNumber));

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
