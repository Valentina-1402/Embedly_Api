using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ServiceResponse<AccountUser>> GetAccountById(Guid accountUserId);

        Task<Account> GetAccountByAccountId(Guid accountId);

        Task<ServiceResponse<string>> ApprovedPendingRequestAccountAprrover(ApprovePendingAccountRequestApprover request, string username, string clientId);

        Task<ServiceResponse<string>> ApprovedPendingRequestAccountInitiator(ApprovePendingAccountRequestDto request, string username, string clientId);

        Task<ServiceResponse<string>> DeclinePendingRequestAccount(DeclinePendingAccountRequestDto request, string username, string clientId);

        Task<ServiceResponse<string>> DeclinePendingRequestAccountApprover(DeclinePendingAccountRequestDto request, string username, string clientId);

        Task<ServiceResponse<TokenRefreshResponse>> RefreshCustomerTokenAync(string username, TokenModel tokenModel);

        Dictionary<string, object> CreateClaims(UserClaims model);
    }
}