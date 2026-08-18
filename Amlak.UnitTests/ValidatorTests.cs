using FluentAssertions;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.Validators.Auth;
using Amlak.Domain.Common;

namespace Amlak.UnitTests;

public class ValidatorTests
{
    private readonly LoginDtoValidator _loginValidator = new();
    private readonly RegisterDtoValidator _registerValidator = new();
    private readonly RefreshTokenDtoValidator _refreshTokenValidator = new();

    [Theory]
    [InlineData("valid@example.com", "Password123", true)]
    [InlineData("", "Password123", false)]
    [InlineData("invalid-email", "Password123", false)]
    [InlineData("valid@example.com", "", false)]
    public void LoginDtoValidator_ShouldValidateCorrectly(string email, string password, bool expectedIsValid)
    {
        var dto = new LoginDto { Email = email, Password = password };
        var result = _loginValidator.Validate(dto);

        result.IsValid.Should().Be(expectedIsValid);
    }

    [Theory]
    [InlineData("John Doe", "john@example.com", "Secret123", Constants.Roles.Admin, true)]
    [InlineData("Jane Doe", "jane@example.com", "Secret123", "", true)] // Role is optional defaults
    [InlineData("", "john@example.com", "Secret123", Constants.Roles.Admin, false)] // Missing name
    [InlineData("John Doe", "notanemail", "Secret123", Constants.Roles.Admin, false)] // Invalid email
    [InlineData("John Doe", "john@example.com", "12345", Constants.Roles.Admin, false)] // Password < 6 chars
    [InlineData("John Doe", "john@example.com", "Secret123", "InvalidRole", false)] // Invalid role
    public void RegisterDtoValidator_ShouldValidateCorrectly(string name, string email, string password, string role, bool expectedIsValid)
    {
        var dto = new RegisterDto
        {
            FullName = name,
            Email = email,
            Password = password,
            Role = role
        };

        var result = _registerValidator.Validate(dto);

        result.IsValid.Should().Be(expectedIsValid);
    }

    [Theory]
    [InlineData("access-token-123", "refresh-token-456", true)]
    [InlineData("", "refresh-token-456", false)]
    [InlineData("access-token-123", "", false)]
    public void RefreshTokenDtoValidator_ShouldValidateCorrectly(string accessToken, string refreshToken, bool expectedIsValid)
    {
        var dto = new RefreshTokenDto { AccessToken = accessToken, RefreshToken = refreshToken };
        var result = _refreshTokenValidator.Validate(dto);

        result.IsValid.Should().Be(expectedIsValid);
    }
}
