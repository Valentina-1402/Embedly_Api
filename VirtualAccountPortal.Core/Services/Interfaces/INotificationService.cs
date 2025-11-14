using VirtualAccountPortal.Core.Dtos.ApplicationUser;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface INotificationService
    {
        Task<ServiceResponse<bool>> SendActivationOtpAsync(NewUserDto user, DateTime currentDateTime);

        Task<ServiceResponse<bool>> SendForgotPasswordEmailsAsync(ForgotPasswordEntryDto forgotPasswordEntry);

        string[] ValidateSettings(AppSettings appSettings);

        Task<BaseApiResponse> LoginViaToken(string Username, string Token);

        Task<OneTokenResponse> VerifyToken(OneTokenRequest model);

        Task<ServiceResponse<bool>> SendSessionValidationOTO(string email);
    }
}