namespace VirtualAccountPortal.Shared.Models
{
    public class GenerateOtpRequest
    {
        public string Mobile { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ClientID { get; set; } = string.Empty;
    }

    public class ValidateOtpRequest
    {
        public string Email { get; set; } = string.Empty;
        public string OTP { get; set; } = string.Empty;
    }

    public class SignUpOtpRequest
    {
        public string OTP { get; set; } = string.Empty;
    }

    public class VerifyResetPasswordOTP
    {
        public string Email { get; set; }
        public string Otp { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class GenerateOtpResponse
    {
        public string ResponseCode { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class ValidateOtpResponse
    {
        public string ResponseCode { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class VerifySessionOTP
    {
        public string Email { get; set; }
        public string Otp { get; set; }
    }
}