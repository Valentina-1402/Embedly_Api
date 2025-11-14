using Serilog;
using VirtualAccountPortal.Core.Dtos.CustomerCharge;
using VirtualAccountPortal.Core.Models;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class CustomerChargeService : ICustomerChargeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerChargeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResponse<string>> AddNewCustomerChargeAsync(AddNewCustomerCharge request, string username)
        {
            try
            {
                ServiceResponse<string> response = new();

                if (request is null)
                {
                    response.Message = "request can not be null";
                    response.AddError(response.Message);
                    return response;
                }

                var getAllCustomerCharges = await GetAllCustomerChargesAsync();

                if (getAllCustomerCharges.Data.Any(x => x.Fintech == request.Fintech))
                {
                    response.Message = $"Method AddNewCustomerChargeAsync: fintech with the name {request.Fintech} already exist";
                    response.AddError(response.Message);
                    return response;
                }

                var addNewCharge = new CustomerCharge
                {
                    Fintech = request.Fintech,
                    Charge = request.Charge,
                    CapAmount = request.CapAmount,
                    Percentage = request.Percentage,
                    SettlementAccountNumber = request.SettlementAccountNumber
                };

                await _unitOfWork.CustomerChargeRepository.Add(addNewCharge);
                await _unitOfWork.CompletedAsync(username);
                response.Message = "customer charge added successfully";
                return response;
            }
            catch (Exception ex)
            {
                Log.Error($"Method: AddNewCustomerChargeAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceResponse<string>> DeleteCustomerServiceChargeAsync(Guid request, string username)
        {
            try
            {
                ServiceResponse<string> response = new();

                var getCustomerCharge = await _unitOfWork.CustomerChargeRepository.Get(x => x.Id == request && x.IsActive);

                if (getCustomerCharge is null)
                {
                    response.Message = $"charge not found for this {request}";
                    Log.Error(response.Message);
                    response.Data = response.Message;
                    return response;
                }

                getCustomerCharge.IsDeleted = true;
                getCustomerCharge.IsActive = false;
                getCustomerCharge.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.CustomerChargeRepository.Upsert(getCustomerCharge);
                await _unitOfWork.CompletedAsync(username);
                Log.Information($"Method DeleteCustomerServiceChargeAsync: deleted successfully request: {request}");
                return response;
            }
            catch (Exception ex)
            {
                Log.Error($"Method: DeleteCustomerServiceChargeAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceResponse<List<CustomerChargeDto>>> GetAllCustomerChargesAsync()
        {
            try
            {
                ServiceResponse<List<CustomerChargeDto>> response = new();

                List<CustomerChargeDto> result = new();

                Log.Information($"Method: GetAllCustomerChargesAsync about to get all customer charges");

                var customerCharge = await _unitOfWork.CustomerChargeRepository.GetAll(x => x.IsActive);

                if (customerCharge == null)
                {
                    response.Message = "no data found";
                    response.AddError(response.Message);
                    Log.Error($"Method: GetAllCustomerChargesAsync: {response.Message}");
                    return response;
                }

                foreach (var item in customerCharge)
                {
                    CustomerChargeDto charge = new CustomerChargeDto()
                    {
                        Charge = item.Charge,
                        Id = item.Id,
                        Fintech = item.Fintech,
                        Percentage = item.Percentage,
                        CapAmount = item.CapAmount,
                        SettlementAccountNumber = item.SettlementAccountNumber
                    };
                    result.Add(charge);
                }
                Log.Information($"Method: GetAllCustomerChargesAsync: successfully get all customer charges");
                response.Message = "charges fetched successfully";
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error($"Method: GetAllCustomerChargesAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceResponse<CustomerChargeDto>> GetCustomerChargeByIdAsync(Guid id)
        {
            try
            {
                ServiceResponse<CustomerChargeDto> response = new();

                Log.Information($"Method: GetCustomerChargeByIdAsync about to get customer charge by id {id}");

                var customerCharge = await _unitOfWork.CustomerChargeRepository.Get(x => x.Id == id && x.IsActive);
                if (customerCharge is null)
                {
                    response.Message = $"no data found for this {id}";
                    response.AddError(response.Message);
                    Log.Error($"Method: GetCustomerChargeByIdAsync: {response.Message}");
                    return response;
                }

                CustomerChargeDto result = new()
                {
                    Charge = customerCharge.Charge,
                    Id = id,
                    Fintech = customerCharge.Fintech,
                    Percentage = customerCharge.Percentage,
                    CapAmount = customerCharge.CapAmount,
                    SettlementAccountNumber = customerCharge.SettlementAccountNumber
                };

                response.Message = "success";
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error($"Method: GetCustomerChargeByIdAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<ServiceResponse<string>> UpdateCustomerServiceChargeAsync(CustomerChargeDto request, string username)
        {
            try
            {
                ServiceResponse<string> response = new();

                var getCustomerCharge = await _unitOfWork.CustomerChargeRepository.Get(x => x.Id == request.Id && x.IsActive);

                if (getCustomerCharge is null)
                {
                    response.Message = $"charge not found for this {request.Id}";
                    Log.Error(response.Message);
                    response.Data = response.Message;
                    return response;
                }

                getCustomerCharge.Fintech = request.Fintech;
                getCustomerCharge.Charge = request.Charge;
                getCustomerCharge.Percentage = request.Percentage;
                getCustomerCharge.CapAmount = request.CapAmount;
                getCustomerCharge.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.CustomerChargeRepository.Upsert(getCustomerCharge);
                await _unitOfWork.CompletedAsync(username);
                Log.Information($"Method UpdateCustomerServiceChargeAsync: update successful for {request.Id}");
                return response;
            }
            catch (Exception ex)
            {
                Log.Error($"Method: UpdateCustomerServiceChargeAsync: {ex.Message}");
                throw;
            }
        }
    }
}