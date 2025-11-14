using Microsoft.AspNetCore.Identity;
using VirtualAccountPortal.Core.Dtos.ApplicationUser;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Models
{
    public class AccountUser : IdentityUser<Guid>
    {
        public string EmailAddress { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public bool? IsAccountValid { get; set; } = false;

        public string Password { get; set; } = string.Empty;
        public DateTime LastSignInDate { get; set; } = DateTime.UtcNow;
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
        public DateTime? DateLastUpdated { get; set; }

        public bool? IsFirstTimeLogin { get; set; } = false;
        public string? Avatar { get; set; } = string.Empty;
        public bool? IsEmailSent { get; set; }
        public DateTime? DateSent { get; set; }
        public bool? IsCooperateAdmin { get; set; } = false;
        public bool? IsCooperateViewer { get; set; } = false;
        public bool? IsLogin { get; set; } = false;
        public bool? IsChildAccount { get; set; } = false;

        //public string? SterlingAccountNumber { get; set; }
        public bool? IsIntegratingPartner { get; set; }

        public UserClaims UserClaimMapper(NewUserDto user)
        {
            return new UserClaims()
            {
                Id = user.Id,
                Email = user.EmailAddress,
                IsCooperateAdmin = user.IsCooperateAdmin,
                IsActive = user.IsActive,
                IsCooperateViewer = user.IsCooperateViewer,
                IsRootAdmin = user.IsRootAdmin,
                //ClientIp = "",
            };
        }
    }
}