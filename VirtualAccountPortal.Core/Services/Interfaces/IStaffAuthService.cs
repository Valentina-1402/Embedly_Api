using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IStaffAuthService
    {
        Task<ServiceResponse<AdminUserSignInResponse>> UserSignInAsync(string clientIp, DateTime? tokenIssuedDate, StaffLoginDto userSignInRequest);

        Task<AuthURLResponseModel> OneTokenLogin(StaffLoginDto request);

        //Task<ServiceResponse<bool>> AuthenticateSigninAsync(OtpModel otpCredentials);

        Task<ServiceResponse<AdminUser>> GetCurrentSignedInUserAsync(Guid id);

        Task<ServiceResponse<string>> CreateAdmin(CreateAdminDto request, string username);

        Task<ServiceResponse<string>> EditAdminRole(EditAdminDto request, string username);

        Task<ServiceResponse<List<GetAllAdminDto>>> GetAllAdmins();

        Task<ServiceResponse<string>> DeleteAdmin(Guid adminUserId, string username);

        Task<ServiceResponse<TokenRefreshResponse>> RefreshAdminTokenAync(string username, TokenModel tokenModel);

        Task<AdminUser> GetUserByUserNameAsync(string userName);

        Task<GetADByEmailReponse> GetADDetailByEmail(string email);

        Task<ServiceResponse<string>> LogoutAsync(string email);

        Task<ServiceResponse<bool>> AuthenticateSigninAsync(OneTokenRequest otpCredentials);
    }
}