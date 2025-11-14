using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.VAccount;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IVirtualAccountService
    {
        Task<CreateAccountResponse> CreateAccount(CreateAccountRequest request);

        Task<GetAccountByPrefixresponse> GetAccountByPrefix(string prefix);

        Task<GetTransactionByAccountNumberResponse> GetTransactionByAccountNumber(string accountNumber, int skip, int take);

        Task<CreateMultipleAccountResponse> CreateMultipleAccount(List<CreateAccountRequest> request);

        Task<UsersCountDto> GetUsersCount();

        Task<UsersCountDto> GetActiveUsersCount();

        Task<GetAllInflows> GetAllInflows();

        Task<GetInflowsByMonth> GetInflowsByMonth();

        Task<GetAllAccountsCount> GetAllAccountsCount();

        Task<GetTransactionsByDate> GetTransactionsByDate(string startDate, string endDate, int skip, int take);

        Task<ServiceResponse<GetTransactionById>> GetTransactionById(Guid id);

        Task<ServiceResponse<GetAllInflows>> GetInflowByAccountNumber(string accountNumber);

        Task<GetCunulativeInflowByAccountNumberDto> GetCumulativeInflowByAccountNumber();

        Task<ServiceResponse<ValidateAccountResponse>> GetAccountDetails(ValidateAccountResquest request);

        Task<ServiceResponse<FullAccountInfoResponse>> GetFullAccountDetails(ValidateAccountResquest request);
    }
}