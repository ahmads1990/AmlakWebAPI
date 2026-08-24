using FluentAssertions;
using Amlak.Application.DTOs.Expenses;
using Amlak.Application.Validators.Expenses;
using Amlak.Domain.Common;
using Xunit;

namespace Amlak.UnitTests.Validators;

public class ExpenseValidatorTests
{
    private readonly CreateExpenseDtoValidator _createValidator = new();
    private readonly UpdateExpenseDtoValidator _updateValidator = new();
    private readonly ListExpensesDtoValidator _listValidator = new();

    [Fact]
    public void CreateExpense_WithValidData_ShouldPassValidation()
    {
        var dto = new CreateExpenseDto
        {
            PropertyId = 1,
            Title = "Annual Building Fire Insurance",
            Category = ExpenseCategory.Insurance,
            Amount = 4500m,
            PaymentMethod = PaymentMethod.BankTransfer,
            Notes = "Policy #INS-2026-99"
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", 100, 1)] // Empty Title
    [InlineData("Insurance", 0, 1)] // Zero Amount
    [InlineData("Insurance", -50, 1)] // Negative Amount
    [InlineData("Insurance", 100, 0)] // Invalid PropertyId
    public void CreateExpense_WithInvalidData_ShouldFailValidation(
        string title, decimal amount, int propertyId)
    {
        var dto = new CreateExpenseDto
        {
            PropertyId = propertyId,
            Title = title,
            Category = ExpenseCategory.Insurance,
            Amount = amount
        };

        var result = _createValidator.Validate(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void UpdateExpense_WithValidData_ShouldPassValidation()
    {
        var dto = new UpdateExpenseDto
        {
            Title = "Municipal Property Tax Q3",
            Category = ExpenseCategory.PropertyTax,
            Amount = 1850m,
            PaymentMethod = PaymentMethod.BankTransfer
        };

        var result = _updateValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void ListExpenses_WithValidData_ShouldPassValidation()
    {
        var dto = new ListExpensesDto
        {
            PageIndex = 1,
            PageSize = 25,
            PropertyId = 2,
            Category = ExpenseCategory.MaintenanceRepair,
            StartDate = DateTime.UtcNow.AddMonths(-1),
            EndDate = DateTime.UtcNow
        };

        var result = _listValidator.Validate(dto);

        result.IsValid.Should().BeTrue();
    }
}
