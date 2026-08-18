using System.Security.Claims;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Amlak.Domain.Common;
using Amlak.Domain.Entities.Identity;
using Amlak.Domain.Enums;
using Amlak.Infrastructure.Configurations;
using Amlak.Infrastructure.Helpers;

namespace Amlak.UnitTests.Security;

public class SecurityTests
{
    private readonly TokenHelper _tokenHelper;

    public SecurityTests()
    {
        var jwtOptions = Options.Create(new JwtConfig
        {
            SecretKey = "TestSecretKeyForAmlakWebAPIUnitTestingPurposesOnlyWhichIsLongEnough123!",
            Issuer = "AmlakTestIssuer",
            Audience = "AmlakTestAudience",
            AccessTokenExpirationMinutes = 60,
            RefreshTokenExpirationDays = 7
        });

        _tokenHelper = new TokenHelper(jwtOptions);
    }

    [Fact]
    public void PasswordHelper_ShouldHashAndVerifyPasswordCorrectly()
    {
        // Arrange
        var password = "SecurePassword@123";

        // Act
        var hash = PasswordHelper.HashPassword(password);
        var isValid = PasswordHelper.VerifyPassword(password, hash);
        var isInvalid = PasswordHelper.VerifyPassword("WrongPassword", hash);

        // Assert
        hash.Should().NotBeNullOrWhiteSpace();
        hash.Should().NotBe(password);
        isValid.Should().BeTrue();
        isInvalid.Should().BeFalse();
    }

    [Fact]
    public void TokenHelper_ShouldGenerateValidAccessTokenWithClaims()
    {
        // Arrange
        var user = new AppUser
        {
            Id = 42,
            FullName = "John Doe",
            Email = "john.doe@example.com",
            Role = UserRole.PropertyManager
        };

        // Act
        var (token, expiresAt) = _tokenHelper.GenerateAccessToken(user);
        var principal = _tokenHelper.GetPrincipalFromExpiredToken(token);

        // Assert
        token.Should().NotBeNullOrWhiteSpace();
        expiresAt.Should().BeAfter(DateTime.UtcNow);
        principal.Should().NotBeNull();

        var userIdClaim = principal!.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var emailClaim = principal.FindFirst(ClaimTypes.Email)?.Value;
        var roleClaim = principal.FindFirst(ClaimTypes.Role)?.Value;

        userIdClaim.Should().Be("42");
        emailClaim.Should().Be("john.doe@example.com");
        roleClaim.Should().Be("PropertyManager");
    }

    [Fact]
    public void TokenHelper_ShouldGenerateValidRefreshToken()
    {
        // Act
        var refreshToken = _tokenHelper.GenerateRefreshToken(42);

        // Assert
        refreshToken.Should().NotBeNull();
        refreshToken.UserId.Should().Be(42);
        refreshToken.Token.Should().NotBeNullOrWhiteSpace();
        refreshToken.ExpiryDate.Should().BeAfter(DateTime.UtcNow);
        refreshToken.IsRevoked.Should().BeFalse();
        refreshToken.IsActive.Should().BeTrue();
    }
}
