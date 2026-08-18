using FluentAssertions;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;

namespace Amlak.UnitTests.Extensions;

public class ServiceResultExtensionTests
{
    [Theory]
    [InlineData(UserOperationResult.Success, ApiErrorCode.None)]
    [InlineData(UserOperationResult.EmailDuplicated, ApiErrorCode.EmailAlreadyExists)]
    [InlineData(UserOperationResult.InvalidCredentials, ApiErrorCode.InvalidCredentials)]
    [InlineData(UserOperationResult.UserNotFound, ApiErrorCode.UserNotFound)]
    [InlineData(UserOperationResult.InvalidUserId, ApiErrorCode.ResourceNotFound)]
    [InlineData(UserOperationResult.ValidationFailed, ApiErrorCode.ValidationFailed)]
    [InlineData(UserOperationResult.TokenGenerationFailed, ApiErrorCode.InternalServerError)]
    [InlineData(UserOperationResult.InvalidRefreshToken, ApiErrorCode.InvalidToken)]
    [InlineData(UserOperationResult.ExpiredRefreshToken, ApiErrorCode.ExpiredToken)]
    [InlineData(UserOperationResult.UnknownError, ApiErrorCode.InternalServerError)]
    public void ToApiErrorCode_ShouldMapCorrectly(UserOperationResult result, ApiErrorCode expectedCode)
    {
        var errorCode = result.ToApiErrorCode();
        errorCode.Should().Be(expectedCode);
    }

    [Theory]
    [InlineData(ApiErrorCode.None, "Success")]
    [InlineData(ApiErrorCode.InvalidCredentials, "Invalid email or password")]
    [InlineData(ApiErrorCode.EmailAlreadyExists, "This email is already registered")]
    [InlineData(ApiErrorCode.ExpiredToken, "Your session has expired. Please login again")]
    [InlineData(ApiErrorCode.InternalServerError, "An unexpected server error occurred")]
    public void GetErrorMessage_ShouldReturnAccurateDescription(ApiErrorCode code, string expectedMessage)
    {
        var message = code.GetErrorMessage();
        message.Should().Be(expectedMessage);
    }
}
