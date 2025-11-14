using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class ForgotPassword : BaseClass
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public bool IsReset { get; set; }
        public bool IsEmailSent { get; set; }
        public string PasswordResetToken { get; set; } = string.Empty;
        public string? Url { get; set; }
        public DateTime? DateSent { get; set; }
    }
}