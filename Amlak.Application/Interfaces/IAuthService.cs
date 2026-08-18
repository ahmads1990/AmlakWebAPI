using Amlak.Application.DTOs.Auth;

namespace Amlak.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto, CancellationToken cancellationToken = default);
    Task<bool> RevokeTokenAsync(string? refreshToken, CancellationToken cancellationToken = default);
    Task<UserDto> GetCurrentUserProfileAsync(CancellationToken cancellationToken = default);
}
