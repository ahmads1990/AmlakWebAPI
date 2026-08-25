using FluentValidation;
using Amlak.Application.DTOs.Currencies;

namespace Amlak.Application.Validators.Currencies;

public class ConvertCurrencyDtoValidator : AbstractValidator<ConvertCurrencyDto>
{
    public ConvertCurrencyDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0).WithMessage("Amount must be greater than or equal to zero.");

        RuleFor(x => x.FromCurrency)
            .NotEmpty().WithMessage("Source currency code is required.")
            .Length(3, 10).WithMessage("Source currency code must be between 3 and 10 characters.");

        RuleFor(x => x.ToCurrency)
            .NotEmpty().WithMessage("Target currency code is required.")
            .Length(3, 10).WithMessage("Target currency code must be between 3 and 10 characters.");
    }
}
