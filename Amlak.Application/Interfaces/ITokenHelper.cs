using System.Security.Claims;
using Amlak.Domain.Entities.Identity;

namespace Amlak.Application.Interfaces;

public interface ITokenHelper
{
    (string Token, DateTime ExpiresAt) GenerateAccessToken(AppUser user);
    RefreshToken GenerateRefreshToken(int userId);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
