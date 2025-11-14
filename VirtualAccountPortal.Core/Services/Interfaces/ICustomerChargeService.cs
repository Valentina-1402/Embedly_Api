using VirtualAccountPortal.Core.Dtos.CustomerCharge;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface ICustomerChargeService
    {
        Task<ServiceResponse<List<CustomerChargeDto>>> GetAllCustomerChargesAsync();

        Task<ServiceResponse<CustomerChargeDto>> GetCustomerChargeByIdAsync(Guid id);

        Task<ServiceResponse<string>> AddNewCustomerChargeAsync(AddNewCustomerCharge request, string username);

        Task<ServiceResponse<string>> UpdateCustomerServiceChargeAsync(CustomerChargeDto request, string username);

        Task<ServiceResponse<string>> DeleteCustomerServiceChargeAsync(Guid request, string username);
    }
}