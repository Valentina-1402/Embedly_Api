using VirtualAccountPortal.Shared.Abstraction;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Models
{
    public class AdminUser : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public int? LoginCount { get; set; }
        public bool? IsLockedOut { get; set; } = false;
        public bool? IsAdmin { get; set; } = false;
        public bool? IsInitiator { get; set; } = false;
        public bool? IsApprover { get; set; } = false;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime? LastLoginActivity { get; set; }
        public bool? IsFirstTimeLogin { get; set; } = false;
        public bool? IsLogin { get; set; } = false;

        public UserClaims UserClaimMapper(AdminUserDto user)
        {
            return new UserClaims()
            {
                Id = user.Id,
                IsAdmin = user.IsAdmin,
                Username = user.UserName,
                Email = user.Email,
                IsAppover = user.IsAppover,
                IsInitiator = user.IsInitiator,
                IsActive = user.IsActive,
                LastLoginActivity = user.LastLoginActivity
                //ClientIp = "",
            };
        }
    }
}