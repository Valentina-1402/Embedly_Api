using Microsoft.AspNetCore.Http;
using VirtualAccountPortal.Core.Dtos.GenratedAccount;
using VirtualAccountPortal.Core.Dtos.VAccount;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IAccountGeneratedService
    {
        Task<ServiceResponse<List<GeneratedAccountResponse>>> GetAllAccountGeneratedByAccountUserId(Guid accountUserId);

        Task<ServiceResponse<GenerateAccountResponse>> GenerateVirtualAccount(GenerateAccountRequest request, Guid accountUserId, string username);

        Task<ServiceResponse<string>> GenerateBulkAccount(IFormFile file, Guid accountUserId, string username);

        Task<ServiceResponse<GetTransactionByAccountNumberResponse>> GetTransactionByAccountNumber(GetTransactionByAccountNumber request);

        Task<ServiceResponse<GetTransactionsByDate>> GetTransactionsByDate(GetTransactionsByDateRequest request);
    }
}