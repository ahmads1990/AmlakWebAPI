using FluentValidation;
using Amlak.Application.DTOs.Currencies;

namespace Amlak.Application.Validators.Currencies;

public class SetExchangeRateDtoValidator : AbstractValidator<SetExchangeRateDto>
{
    public SetExchangeRateDtoValidator()
    {
        RuleFor(x => x.SourceCurrency)
            .NotEmpty().WithMessage("Source currency code is required.")
            .Length(3, 10).WithMessage("Source currency code must be between 3 and 10 characters.");

        RuleFor(x => x.TargetCurrency)
            .NotEmpty().WithMessage("Target currency code is required.")
            .Length(3, 10).WithMessage("Target currency code must be between 3 and 10 characters.");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("Exchange rate must be greater than zero.");
    }
}
