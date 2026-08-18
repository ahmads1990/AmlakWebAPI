using Amlak.Application.DTOs.Auth;

namespace Amlak.Application.Interfaces;

public interface IAuthService
{
    Task<(UserOperationResult Result, AuthResponseDto? Response)> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
    Task<(UserOperationResult Result, AuthResponseDto? Response)> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
    Task<(UserOperationResult Result, AuthResponseDto? Response)> RefreshTokenAsync(RefreshTokenDto refreshTokenDto, CancellationToken cancellationToken = default);
    Task<UserOperationResult> RevokeTokenAsync(RevokeTokenDto revokeTokenDto, CancellationToken cancellationToken = default);
}
