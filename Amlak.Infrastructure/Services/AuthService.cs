using System.Security.Claims;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Amlak.Application.Common.Exceptions;
using Amlak.Application.DTOs.Auth;
using Amlak.Application.Interfaces;
using Amlak.Domain.Common;
using Amlak.Domain.Entities.Identity;
using Amlak.Infrastructure.Persistence;
using Amlak.Infrastructure.Security;

namespace Amlak.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenHelper _tokenHelper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        ITokenHelper tokenHelper,
        ICurrentUserService currentUserService,
        ILogger<AuthService> logger)
    {
        _context = context;
        _tokenHelper = tokenHelper;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for email: {Email}", dto.Email);
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Inactive user attempted login: {Email}", dto.Email);
            throw new UnauthorizedException("Your account is currently disabled. Please contact an administrator.");
        }

        // Generate tokens
        var (accessToken, accessExpiresAt) = _tokenHelper.GenerateAccessToken(user);
        var refreshToken = _tokenHelper.GenerateRefreshToken(user.Id);

        user.LastLoginDate = DateTime.UtcNow;
        user.RefreshTokens.Add(refreshToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshTokenExpiresAt = refreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

        var existingUser = await _context.Users
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (existingUser)
        {
            throw new ValidationException(nameof(dto.Email), "A user with this email address already exists.");
        }

        var role = string.IsNullOrWhiteSpace(dto.Role) ? Constants.Roles.PropertyManager : dto.Role.Trim();

        var user = new AppUser
        {
            FullName = dto.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = PasswordHelper.HashPassword(dto.Password),
            Role = role,
            PhoneNumber = dto.PhoneNumber?.Trim(),
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        var (accessToken, accessExpiresAt) = _tokenHelper.GenerateAccessToken(user);
        var refreshToken = _tokenHelper.GenerateRefreshToken(user.Id);

        user.RefreshTokens.Add(refreshToken);

        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Registered new user: {Email} with role {Role}", user.Email, user.Role);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshTokenExpiresAt = refreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto, CancellationToken cancellationToken = default)
    {
        var principal = _tokenHelper.GetPrincipalFromExpiredToken(dto.AccessToken);
        if (principal == null)
        {
            throw new UnauthorizedException("Invalid access token.");
        }

        var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedException("Invalid token claims.");
        }

        var user = await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedException("User not found or account disabled.");
        }

        var existingRefreshToken = user.RefreshTokens
            .FirstOrDefault(rt => rt.Token == dto.RefreshToken);

        if (existingRefreshToken == null || !existingRefreshToken.IsActive)
        {
            throw new UnauthorizedException("Invalid or expired refresh token.");
        }

        // Revoke the old refresh token (Token rotation pattern)
        existingRefreshToken.IsRevoked = true;
        existingRefreshToken.RevokedDate = DateTime.UtcNow;

        var (newAccessToken, accessExpiresAt) = _tokenHelper.GenerateAccessToken(user);
        var newRefreshToken = _tokenHelper.GenerateRefreshToken(user.Id);
        existingRefreshToken.ReplacedByToken = newRefreshToken.Token;

        user.RefreshTokens.Add(newRefreshToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshTokenExpiresAt = newRefreshToken.ExpiryDate,
            User = user.Adapt<UserDto>()
        };
    }

    public async Task<bool> RevokeTokenAsync(string? refreshToken, CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId;

        if (!string.IsNullOrEmpty(refreshToken))
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken, cancellationToken);

            if (token != null && token.IsActive)
            {
                token.IsRevoked = true;
                token.RevokedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
        }
        else if (currentUserId.HasValue)
        {
            var userTokens = await _context.RefreshTokens
                .Where(rt => rt.UserId == currentUserId.Value && !rt.IsRevoked)
                .ToListAsync(cancellationToken);

            foreach (var token in userTokens)
            {
                token.IsRevoked = true;
                token.RevokedDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        return false;
    }

    public async Task<UserDto> GetCurrentUserProfileAsync(CancellationToken cancellationToken = default)
    {
        var currentUserId = _currentUserService.UserId;
        if (!currentUserId.HasValue)
        {
            throw new UnauthorizedException("You are not authenticated.");
        }

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserId.Value, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", currentUserId.Value);
        }

        return user.Adapt<UserDto>();
    }
}
