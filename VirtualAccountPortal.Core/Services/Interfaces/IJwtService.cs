using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IJwtService
    {
        public string? GenerateToken(string userId, Dictionary<string, object> claims, string email);

        public string? GenerateRefreshToken();

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

        UserClaims? DecodeToken(String Input);

        UserClaims? DecodeAdminToken(String Input);
    }
}