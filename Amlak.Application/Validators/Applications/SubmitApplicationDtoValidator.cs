using FluentValidation;
using Amlak.Application.DTOs.Applications;

namespace Amlak.Application.Validators.Applications;

public class SubmitApplicationDtoValidator : AbstractValidator<SubmitApplicationDto>
{
    public SubmitApplicationDtoValidator()
    {
        RuleFor(x => x.PropertyId)
            .GreaterThan(0).WithMessage("PropertyId must be greater than zero.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("UnitId must be greater than zero.");

        RuleFor(x => x.ApplicantFirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters.");

        RuleFor(x => x.ApplicantLastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(200).WithMessage("Email cannot exceed 200 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(50).WithMessage("Phone number cannot exceed 50 characters.");

        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("National ID or Passport number is required.")
            .MaximumLength(50).WithMessage("National ID cannot exceed 50 characters.");

        RuleFor(x => x.EmploymentStatus)
            .IsInEnum().WithMessage("A valid employment status must be specified.");

        RuleFor(x => x.AnnualIncome)
            .GreaterThanOrEqualTo(0).WithMessage("Annual income cannot be negative.");

        RuleFor(x => x.LeaseTermMonths)
            .InclusiveBetween(1, 60).WithMessage("Lease term must be between 1 and 60 months.");
    }
}
