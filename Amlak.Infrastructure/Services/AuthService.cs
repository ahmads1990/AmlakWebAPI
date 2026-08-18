using System.Security.Claims;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities.Identity;
using Amlak.Domain.Enums;
using Amlak.Infrastructure.Data;
using Amlak.Infrastructure.Helpers;

namespace Amlak.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenHelper _tokenHelper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        ITokenHelper tokenHelper,
        ILogger<AuthService> logger)
    {
        _context = context;
        _tokenHelper = tokenHelper;
        _logger = logger;
    }

    public async Task<(UserOperationResult Result, AuthResponseDto? Response)> LoginAsync(
        LoginDto loginDto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(loginDto.Email) || string.IsNullOrWhiteSpace(loginDto.Password))
        {
            return (UserOperationResult.ValidationFailed, null);
        }

        var normalizedEmail = loginDto.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user is null || !PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for email: {Email}", loginDto.Email);
            return (UserOperationResult.InvalidCredentials, null);
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt by inactive user: {UserId}", user.Id);
            return (UserOperationResult.InvalidCredentials, null);
        }

        var (accessToken, expiresAt) = _tokenHelper.GenerateAccessToken(user);
        var refreshToken = _tokenHelper.GenerateRefreshToken(user.Id);

        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} logged in successfully", user.Id);

        var response = new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresAt = expiresAt,
            RefreshTokenExpiresAt = refreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };

        return (UserOperationResult.Success, response);
    }

    public async Task<(UserOperationResult Result, AuthResponseDto? Response)> RegisterAsync(
        RegisterDto registerDto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(registerDto.Email) ||
            string.IsNullOrWhiteSpace(registerDto.Password) ||
            string.IsNullOrWhiteSpace(registerDto.FullName))
        {
            return (UserOperationResult.ValidationFailed, null);
        }

        var normalizedEmail = registerDto.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.Users
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning("Registration failed: Email {Email} already exists", registerDto.Email);
            return (UserOperationResult.EmailDuplicated, null);
        }

        var user = new AppUser
        {
            FullName = registerDto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = PasswordHelper.HashPassword(registerDto.Password),
            Role = registerDto.Role ?? UserRole.Tenant,
            PhoneNumber = registerDto.PhoneNumber?.Trim(),
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var (accessToken, expiresAt) = _tokenHelper.GenerateAccessToken(user);
        var refreshToken = _tokenHelper.GenerateRefreshToken(user.Id);

        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("New user registered successfully: {UserId} with role {Role}", user.Id, user.Role);

        var response = new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresAt = expiresAt,
            RefreshTokenExpiresAt = refreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };

        return (UserOperationResult.Success, response);
    }

    public async Task<(UserOperationResult Result, AuthResponseDto? Response)> RefreshTokenAsync(
        RefreshTokenDto refreshTokenDto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshTokenDto.AccessToken) || string.IsNullOrWhiteSpace(refreshTokenDto.RefreshToken))
        {
            return (UserOperationResult.ValidationFailed, null);
        }

        var principal = _tokenHelper.GetPrincipalFromExpiredToken(refreshTokenDto.AccessToken);
        if (principal is null)
        {
            _logger.LogWarning("Invalid access token provided for token refresh");
            return (UserOperationResult.InvalidRefreshToken, null);
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Cannot parse user ID from token claims");
            return (UserOperationResult.InvalidUserId, null);
        }

        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null || !user.IsActive)
        {
            _logger.LogWarning("User not found or inactive for refresh token: {UserId}", userId);
            return (UserOperationResult.UserNotFound, null);
        }

        var existingToken = user.RefreshTokens.FirstOrDefault(rt => rt.Token == refreshTokenDto.RefreshToken);
        if (existingToken is null)
        {
            _logger.LogWarning("Refresh token not found for user: {UserId}", userId);
            return (UserOperationResult.InvalidRefreshToken, null);
        }

        if (existingToken.IsRevoked)
        {
            _logger.LogWarning("Revoked refresh token used for user: {UserId}. Possible token compromise.", userId);
            return (UserOperationResult.InvalidRefreshToken, null);
        }

        if (existingToken.ExpiryDate <= DateTime.UtcNow)
        {
            _logger.LogWarning("Expired refresh token for user: {UserId}", userId);
            return (UserOperationResult.ExpiredRefreshToken, null);
        }

        // Generate new token pair and rotate refresh token
        var (newAccessToken, expiresAt) = _tokenHelper.GenerateAccessToken(user);
        var newRefreshToken = _tokenHelper.GenerateRefreshToken(user.Id);

        existingToken.IsRevoked = true;
        existingToken.RevokedDate = DateTime.UtcNow;
        existingToken.ReplacedByToken = newRefreshToken.Token;

        await _context.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refreshed tokens successfully for user: {UserId}", user.Id);

        var response = new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            AccessTokenExpiresAt = expiresAt,
            RefreshTokenExpiresAt = newRefreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };

        return (UserOperationResult.Success, response);
    }

    public async Task<UserOperationResult> RevokeTokenAsync(
        RevokeTokenDto revokeTokenDto,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(revokeTokenDto.RefreshToken))
        {
            return UserOperationResult.ValidationFailed;
        }

        var token = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == revokeTokenDto.RefreshToken, cancellationToken);

        if (token is null)
        {
            _logger.LogWarning("Attempted to revoke non-existent token");
            return UserOperationResult.InvalidRefreshToken;
        }

        if (token.IsRevoked)
        {
            return UserOperationResult.Success; // Already revoked
        }

        token.IsRevoked = true;
        token.RevokedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Token revoked successfully: {TokenId}", token.Id);

        return UserOperationResult.Success;
    }
}
