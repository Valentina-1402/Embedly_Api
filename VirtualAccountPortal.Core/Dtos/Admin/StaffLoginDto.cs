namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class StaffLoginDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        //[Required]
        //public string? Device { get; set; }
        //public string? Location { get; set; }
    }

    public class StaffOTPValidityDto
    {
        [Required]
        public string MToken { get; set; }

        public string Username { get; set; }
    }

    public class OtpModel
    {
        [Required]
        public string userName { get; set; }

        [RegularExpression("[0-9]+", ErrorMessage = "Only digits can be accepted")]
        [StringLength(6, ErrorMessage = "Token is of 6 digits length", MinimumLength = 6)]
        [Required]
        public string token { get; set; }
    }
}