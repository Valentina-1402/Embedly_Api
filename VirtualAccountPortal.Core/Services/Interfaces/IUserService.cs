using VirtualAccountPortal.Core.Dtos.ApplicationUser;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<AuthenticateUserDto>> RegisterAsync(RegisterUserDto request, DateTime currentDateTime);

        Task<ServiceResponse<AuthenticateUserDto>> AuthenticateAsync(AuthenticateCredentialsDto model, DateTime currentDateTime);

        Task<ServiceResponse<BaseApiResponse>> AccountVerificationAsync(ValidateOtpRequest validateOtp, DateTime currentDateTime);

        Task<ServiceResponse<bool>> AccountPhoneEmailVerificationAsync(ValidateOtpRequest validateOtp);

        Task<ServiceResponse<bool>> ForgotPasswordAsync(ForgotPasswordModel model, DateTime currentDateTime);

        Task<ServiceResponse<VerificationResponseDto>> VerifyResetPasswordAsync(ResetPasswordModel model, DateTime currentDateTime);

        Task<ServiceResponse<VerificationResponseDto>> ResetPasswordAsync(ResetPasswordModel model, DateTime currentDateTime);

        Task<ServiceResponse<bool>> DeleteAsync(Guid id, DateTime currentDateTime);

        Task<ServiceResponse<bool>> ResendVerificationCodeAsync(string email, DateTime currentDateTime);

        Task<ServiceResponse<bool>> ConfirmPassword(ConfrimPasswordModel model);

        Task<ServiceResponse<string>> UploadAvatar(string avartarUrl, Guid accountUserId, string username);

        Task<ServiceResponse<bool>> ResetPasswordVerificationAsync(VerifyResetPasswordOTP validateOtp, DateTime currentDateTime);

        Task<ServiceResponse<string>> LogoutAsync(string email);

        Task<ServiceResponse<string>> ValidateAccount(string accountNumber);

        Task<ServiceResponse<bool>> AccountSignUpVerificationAsync(SignUpOtpRequest validateOtp);

        Task<ServiceResponse<string>> ValidateUserSession(string email);

        Task<ServiceResponse<bool>> SessionDeactivationVerificationAsync(VerifySessionOTP validateOtp);
    }
}