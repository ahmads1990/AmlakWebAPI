using FluentAssertions;
using Amlak.Application.DTOs.RentRoll;
using Amlak.Application.Validators.RentRoll;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class RentRollValidatorTests
{
    private readonly RecordPaymentDtoValidator _recordValidator = new();
    private readonly ListRentRollDtoValidator _listValidator = new();

    [Fact]
    public void RecordPaymentDto_ValidData_ShouldPassValidation()
    {
        var dto = new RecordPaymentDto
        {
            RentPaymentId = 1,
            PaymentAmount = 2500,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = PaymentMethod.BankTransfer,
            TransactionReference = "TXN-998811",
            ReceiptNumber = "REC-001",
            Notes = "On-time wire transfer"
        };

        var result = _recordValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RecordPaymentDto_InvalidPaymentId_ShouldFailValidation(int paymentId)
    {
        var dto = new RecordPaymentDto
        {
            RentPaymentId = paymentId,
            PaymentAmount = 2500,
            PaymentDate = DateTime.UtcNow
        };

        var result = _recordValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RecordPaymentDto.RentPaymentId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void RecordPaymentDto_InvalidPaymentAmount_ShouldFailValidation(decimal amount)
    {
        var dto = new RecordPaymentDto
        {
            RentPaymentId = 1,
            PaymentAmount = amount,
            PaymentDate = DateTime.UtcNow
        };

        var result = _recordValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(RecordPaymentDto.PaymentAmount));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void ListRentRollDto_InvalidMonth_ShouldFailValidation(int month)
    {
        var dto = new ListRentRollDto
        {
            Month = month
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(ListRentRollDto.Month));
    }

    [Fact]
    public void ListRentRollDto_ValidData_ShouldPassValidation()
    {
        var dto = new ListRentRollDto
        {
            PageIndex = 1,
            PageSize = 25,
            Status = RentPaymentStatus.Pending,
            Month = 8,
            Year = 2026
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }
}
