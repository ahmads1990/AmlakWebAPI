using FluentAssertions;
using Amlak.Application.DTOs.Audit;
using Amlak.Application.Validators.Audit;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class AuditValidatorTests
{
    private readonly ListAuditLogsDtoValidator _listValidator = new();

    [Fact]
    public void ListAuditLogs_ValidParams_ShouldPass()
    {
        var dto = new ListAuditLogsDto
        {
            PageIndex = 1,
            PageSize = 20,
            Action = AuditAction.RentAdjusted,
            DateFrom = DateTime.UtcNow.AddDays(-7),
            DateTo = DateTime.UtcNow
        };

        var result = _listValidator.Validate(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ListAuditLogs_InvalidPageIndex_ShouldFail()
    {
        var dto = new ListAuditLogsDto
        {
            PageIndex = 0,
            PageSize = 20
        };

        var result = _listValidator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ListAuditLogsDto.PageIndex));
    }

    [Fact]
    public void ListAuditLogs_DateToBeforeDateFrom_ShouldFail()
    {
        var dto = new ListAuditLogsDto
        {
            PageIndex = 1,
            PageSize = 20,
            DateFrom = DateTime.UtcNow,
            DateTo = DateTime.UtcNow.AddDays(-5)
        };

        var result = _listValidator.Validate(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ListAuditLogsDto.DateTo));
    }
}
