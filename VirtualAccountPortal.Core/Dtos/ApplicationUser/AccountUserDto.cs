namespace VirtualAccountPortal.Core.Dtos.ApplicationUser
{
    //public class AccountUserDto
    //{
    //    public Guid Id { get; set; }
    //    public string BusinessName { get; set; } = string.Empty;
    //    public string Email { get; set; } = string.Empty;
    //    public string? PhoneNumber { get; set; }
    //    public string AccessToken { get; set; } = string.Empty;
    //    public string RefreshToken { get; set; } = string.Empty;
    //}

    public class AuthenticateCredentialsDto
    {
        [Required]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthenticateUserDto
    {
        public Guid Id { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Avatar { get; set; }
        public string? OnboardingStatus { get; set; }
        public string? AccountNumber { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool IsCoorperateAdmin { get; set; }
        public bool IsCoorperateViewer { get; set; }
        public bool IsFirstTimeLogin { get; set; }
        public bool? IsChildAccount { get; set; }
        public bool? IsIntegratingPartner { get; set; }

        public Guid? AccountId { get; set; }
    }

    public class ForgotPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class NewUserDto
    {
        public Guid Id { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? BusinessName { get; set; }
        public string? EmailVerificationToken { get; set; }
        public bool IsActive { get; set; }
        public bool IsCooperateAdmin { get; set; }
        public bool IsCooperateViewer { get; set; }
        public bool IsRootAdmin { get; set; }
        public DateTime DateCreated { get; set; }
    }

    public class ForgotPasswordEntryDto
    {
        public string Email { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        //public string? Url { get; set; }
    }

    public class ResetPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 8)]
        public string NewPassword { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 8)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class TokenDto
    {
        [Required]
        public string Email { get; set; } = string.Empty;
    }

    public class ConfrimPasswordModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}