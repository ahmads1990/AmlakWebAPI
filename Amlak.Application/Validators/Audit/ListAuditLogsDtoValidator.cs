using FluentValidation;
using Amlak.Application.DTOs.Audit;

namespace Amlak.Application.Validators.Audit;

public class ListAuditLogsDtoValidator : AbstractValidator<ListAuditLogsDto>
{
    public ListAuditLogsDtoValidator()
    {
        RuleFor(x => x.PageIndex)
            .GreaterThanOrEqualTo(1).WithMessage("Page index must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.Action)
            .IsInEnum().WithMessage("Invalid audit action filter.")
            .When(x => x.Action.HasValue);

        RuleFor(x => x.DateTo)
            .GreaterThanOrEqualTo(x => x.DateFrom!.Value)
            .WithMessage("DateTo must be greater than or equal to DateFrom.")
            .When(x => x.DateFrom.HasValue && x.DateTo.HasValue);
    }
}
