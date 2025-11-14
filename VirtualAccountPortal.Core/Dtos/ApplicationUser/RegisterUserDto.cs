namespace VirtualAccountPortal.Core.Dtos.ApplicationUser
{
    public class RegisterUserDto
    {
        [Required]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(11, ErrorMessage = "Invalid Phone Number", MinimumLength = 11)]
        [RegularExpression(@"0([7][0]|[8,9][0,1])\d{8}$", ErrorMessage = "Invalid Phone Number Format")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string BusinessName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool IsIntegratedPartner { get; set; } = false;

        [Required]
        public string BusinessCategory { get; set; } = string.Empty;

        public string NameEnquiryUrl { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string FundsTransferUrl { get; set; } = string.Empty;

        [StringLength(11, ErrorMessage = "Invalid Account Number", MinimumLength = 10)]
        [Required]
        public string? SterlingAccount { get; set; }
    }
}