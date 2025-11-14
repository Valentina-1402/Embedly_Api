using System;
using System.IdentityModel.Tokens.Jwt;
using UAParser;
using static System.Net.WebRequestMethods;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class JwtService : IJwtService
    {
        private readonly AppSettings _appSettings;
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public JwtService(IOptions<AppSettings> appSettings, AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _appSettings = appSettings.Value;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GenerateToken(string userId, Dictionary<string, object> claims, string email)
        {
            if (_appSettings.JwtSettings == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            var userValidation = _context.UserValidations.FirstOrDefault(x => x.EmailAddress == email);
            var SessionIdGuid = Guid.NewGuid().ToString();
            var browserName = GetClientBrowserName();
            DateTime currentTime = DateTime.UtcNow;
            var expiration = DateTime.UtcNow.AddSeconds(_appSettings.JwtSettings.AccessTokenExpiryInSeconds);

            var jwtSettings = _appSettings.JwtSettings;

            var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[] { new Claim(ClaimTypes.Sid, userId) }),
                Issuer = jwtSettings.Issuer,
                Audience = jwtSettings.Audience,
                Claims = claims,
                Expires = expiration,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                IssuedAt = DateTime.UtcNow
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            userValidation.CurrentSessionId = SessionIdGuid;
            userValidation.ExpiresIn = expiration;
            userValidation.IsSessionActive = true;
            userValidation.Browser = browserName;
            _context.SaveChanges();

            return tokenHandler.WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            if (_appSettings.JwtSettings == null)
            {
                return null;
            }

            var jwtSettings = _appSettings.JwtSettings;

            var Key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Key),
                ClockSkew = TimeSpan.Zero,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
            JwtSecurityToken? jwtSecurityToken = securityToken as JwtSecurityToken;
            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                ///throw new SecurityTokenException("Invalid token");
                return null;
            }

            return principal;
        }

        public UserClaims? DecodeToken(String Input)
        {
            if (_appSettings.JwtSettings == null)
            {
                return null;
            }

            var jwtSettings = _appSettings.JwtSettings;

            var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);
            var handler = new JwtSecurityTokenHandler();
            var tokenSecure = handler.ReadToken(Input) as SecurityToken;
            var validations = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
            };
            var claims = handler.ValidateToken(Input, validations, out tokenSecure);
            if (claims != null)
            {
                return new UserClaims
                {
                    Id = Guid.Parse(claims.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid)?.Value ?? ""),
                    Email = claims.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value ?? "",
                    IsActive = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isActive")?.Value ?? ""),
                    IsCooperateAdmin = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isCooperateAdmin")?.Value ?? ""),
                    IsCooperateViewer = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isCooperateViewer")?.Value ?? ""),
                    //IsAppover = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isApprover")?.Value ?? ""),
                    //IsInitiator = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isInitiator")?.Value ?? ""),
                    //IsAdmin = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isAdmin")?.Value ?? ""),
                    // Username = claims.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value ?? ""
                };
            }
            return null;
        }

        public UserClaims? DecodeAdminToken(String Input)
        {
            if (_appSettings.JwtSettings == null)
            {
                return null;
            }

            var jwtSettings = _appSettings.JwtSettings;

            var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);
            var handler = new JwtSecurityTokenHandler();
            var tokenSecure = handler.ReadToken(Input);
            var validations = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
            };
            var claims = handler.ValidateToken(Input, validations, out tokenSecure);
            if (claims != null)
            {
                return new UserClaims
                {
                    Id = Guid.Parse(claims.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Sid)?.Value ?? ""),
                    Email = claims.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value ?? "",
                    IsActive = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isActive")?.Value ?? ""),
                    IsAppover = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isApprover")?.Value ?? ""),
                    IsInitiator = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isInitiator")?.Value ?? ""),
                    IsAdmin = Convert.ToBoolean(claims.Claims.FirstOrDefault(x => x.Type == "isAdmin")?.Value ?? ""),
                    Username = claims.Claims.FirstOrDefault(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value ?? ""
                };
            }
            return null;
        }

        public string GetClientBrowserName()
        {
            string userAgent = _httpContextAccessor.HttpContext.Request.Headers["User-Agent"].ToString();
            var parser = Parser.GetDefault();
            ClientInfo clientInfo = parser.Parse(userAgent);
            _ = clientInfo.UserAgent;
            return clientInfo.UserAgent.Family;
            //return browserName;
        }
    }
}