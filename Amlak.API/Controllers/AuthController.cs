using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Amlak.API.Extensions;
using Amlak.API.Models.Responses;
using Amlak.Application;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.Interfaces;

namespace Amlak.API.Controllers;

public class AuthController : BaseController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Authenticates a user and returns JWT access and refresh tokens.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SuccessResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<AuthResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ApiResponse<AuthResponseDto>> Login([FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        var (result, response) = await _authService.LoginAsync(dto, cancellationToken);

        return result == UserOperationResult.Success
            ? new SuccessResponse<AuthResponseDto>(response!, "Login successful.")
            : new ErrorResponse<AuthResponseDto>(result.ToApiErrorCode());
    }

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SuccessResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<AuthResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ApiResponse<AuthResponseDto>> Register([FromBody] RegisterDto dto, CancellationToken cancellationToken)
    {
        var (result, response) = await _authService.RegisterAsync(dto, cancellationToken);

        return result == UserOperationResult.Success
            ? new SuccessResponse<AuthResponseDto>(response!, "User registered successfully.")
            : new ErrorResponse<AuthResponseDto>(result.ToApiErrorCode());
    }

    /// <summary>
    /// Generates a new access token using a valid refresh token.
    /// </summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(SuccessResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<AuthResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ApiResponse<AuthResponseDto>> RefreshToken([FromBody] RefreshTokenDto dto, CancellationToken cancellationToken)
    {
        var (result, response) = await _authService.RefreshTokenAsync(dto, cancellationToken);

        return result == UserOperationResult.Success
            ? new SuccessResponse<AuthResponseDto>(response!, "Token refreshed successfully.")
            : new ErrorResponse<AuthResponseDto>(result.ToApiErrorCode());
    }

    /// <summary>
    /// Revokes the specified refresh token.
    /// </summary>
    [HttpPost("revoke-token")]
    [Authorize]
    [ProducesResponseType(typeof(SuccessResponse<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse<string>), StatusCodes.Status400BadRequest)]
    public async Task<ApiResponse<string>> RevokeToken([FromBody] RevokeTokenDto dto, CancellationToken cancellationToken)
    {
        var result = await _authService.RevokeTokenAsync(dto, cancellationToken);

        return result == UserOperationResult.Success
            ? new SuccessResponse<string>(string.Empty, "Token revoked successfully.")
            : new ErrorResponse<string>(result.ToApiErrorCode());
    }
}
