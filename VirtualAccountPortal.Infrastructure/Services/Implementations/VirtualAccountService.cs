using Azure.Core;
using Serilog;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class VirtualAccountService : IVirtualAccountService
    {
        private readonly IHttpClientService _httpCLientService;
        private readonly AppSettings _appSettings;

        public VirtualAccountService(IHttpClientService httpClientService, IOptions<AppSettings> options)
        {
            _httpCLientService = httpClientService;
            _appSettings = options.Value;
        }

        public async Task<CreateAccountResponse> CreateAccount(CreateAccountRequest request)
        {
            try
            {
                Log.Information($"Method CreateAccount {JsonConvert.SerializeObject(request)}");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = _appSettings.VirtualAccount.CreateAccount;

                Log.Information($"Method CreateAccount: {baseUrl}{url}");
                var createAccount = await _httpCLientService.PostAsync(request, baseUrl, url);

                var stream = await createAccount.Content.ReadAsStringAsync();

                if (!createAccount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                CreateAccountResponse? response = JsonConvert.DeserializeObject<CreateAccountResponse>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<CreateMultipleAccountResponse> CreateMultipleAccount(List<CreateAccountRequest> request)
        {
            try
            {
                Log.Information($"Method CreateMultipleAccount {JsonConvert.SerializeObject(request)}");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = _appSettings.VirtualAccount.CreateMultipleAccount;
                var createAccount = await _httpCLientService.PostAsync(request, baseUrl, url);

                var stream = await createAccount.Content.ReadAsStringAsync();

                if (!createAccount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                CreateMultipleAccountResponse? response = JsonConvert.DeserializeObject<CreateMultipleAccountResponse>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetAccountByPrefixresponse> GetAccountByPrefix(string prefix)
        {
            try
            {
                Log.Information($"Method GetAccountByPrefix {JsonConvert.SerializeObject(prefix)}");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetAccountCreatedByPrefix}/{prefix}";
                var getAccounts = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getAccounts.Content.ReadAsStringAsync();

                if (!getAccounts.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetAccountByPrefixresponse? response = JsonConvert.DeserializeObject<GetAccountByPrefixresponse>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetTransactionByAccountNumberResponse> GetTransactionByAccountNumber(string accountNumber, int skip, int take)
        {
            try
            {
                Log.Information($"Method GetTransactionByAccountNumber {JsonConvert.SerializeObject(accountNumber)}");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetTransactionByAccountNumber}accountNumber={accountNumber}&skip={skip}&take={take}";
                var getTransactions = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getTransactions.Content.ReadAsStringAsync();

                if (!getTransactions.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetTransactionByAccountNumberResponse? response = JsonConvert.DeserializeObject<GetTransactionByAccountNumberResponse>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<UsersCountDto> GetUsersCount()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetUsersCount}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                UsersCountDto? response = JsonConvert.DeserializeObject<UsersCountDto>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<UsersCountDto> GetActiveUsersCount()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetActiveUsersCount}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                UsersCountDto? response = JsonConvert.DeserializeObject<UsersCountDto>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetAllInflows> GetAllInflows()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetAllInflows}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetAllInflows? response = JsonConvert.DeserializeObject<GetAllInflows>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetInflowsByMonth> GetInflowsByMonth()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetInflowsByMonth}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetInflowsByMonth? response = JsonConvert.DeserializeObject<GetInflowsByMonth>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetCunulativeInflowByAccountNumberDto> GetCumulativeInflowByAccountNumber()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetCumulativeInflowByAccountNumber}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetCunulativeInflowByAccountNumberDto? response = JsonConvert.DeserializeObject<GetCunulativeInflowByAccountNumberDto>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetAllAccountsCount> GetAllAccountsCount()
        {
            try
            {
                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetAllAccountsCount}";
                var getUsersCount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getUsersCount.Content.ReadAsStringAsync();

                if (!getUsersCount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetAllAccountsCount? response = JsonConvert.DeserializeObject<GetAllAccountsCount>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<GetTransactionsByDate> GetTransactionsByDate(string startDate, string endDate, int skip, int take)
        {
            try
            {
                Log.Information($"Method GetTransactionsByDate ");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetTransactionsByDate}startDate={startDate}&enDate={endDate}&skip={skip}&take={take}";
                var getTransactions = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getTransactions.Content.ReadAsStringAsync();

                if (!getTransactions.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                GetTransactionsByDate? response = JsonConvert.DeserializeObject<GetTransactionsByDate>(stream);
                if (response == null) return null;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetTransactionById>> GetTransactionById(Guid id)
        {
            ServiceResponse<GetTransactionById> response = new();
            GetTransactionById? result = new();
            try
            {
                Log.Information($"Method GetTransactionsById ");

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetTransactionById}/{id}";
                var getTransactions = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getTransactions.Content.ReadAsStringAsync();

                if (!getTransactions.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                result = JsonConvert.DeserializeObject<GetTransactionById>(stream);
                if (result == null) return null;
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetAllInflows>> GetInflowByAccountNumber(string accountNumber)
        {
            ServiceResponse<GetAllInflows> response = new();
            GetAllInflows? result = new();
            try
            {
                Log.Information($"Method GetInflowByAccountNumber ");

                string trim = accountNumber.Trim();

                string baseUrl = _appSettings.VirtualAccount.BaseUrl;
                string url = $"{_appSettings.VirtualAccount.GetInflowByAccountNumber}/{trim}";
                var getTransactions = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await getTransactions.Content.ReadAsStringAsync();

                if (!getTransactions.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                result = JsonConvert.DeserializeObject<GetAllInflows>(stream);
                if (result == null) return null;
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<ValidateAccountResponse>> GetAccountDetails(ValidateAccountResquest request)
        {
            ServiceResponse<ValidateAccountResponse> response = new();
            try
            {
                Log.Information($"Method GetAccountDetails {JsonConvert.SerializeObject(request)}");

                string baseUrl = _appSettings.AccountSettings.BaseUrl;
                string url = _appSettings.AccountSettings.AccountDetails;

                Log.Information($"Method GetAccountDetails: {baseUrl}{url}");
                var validateAccount = await _httpCLientService.PostAsync(request, baseUrl, url);

                var stream = await validateAccount.Content.ReadAsStringAsync();

                if (!validateAccount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                ValidateAccountResponse? result = JsonConvert.DeserializeObject<ValidateAccountResponse>(stream);
                if (result == null) return null;
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<FullAccountInfoResponse>> GetFullAccountDetails(ValidateAccountResquest request)
        {
            ServiceResponse<FullAccountInfoResponse> response = new();
            try
            {
                Log.Information($"Method GetFullAccountDetails {JsonConvert.SerializeObject(request)}");

                string trim = request.nuban.Trim();

                string baseUrl = _appSettings.AccountSettings.FullAccountInfo;
                string url = trim;

                Log.Information($"Method GetFullAccountDetails: {baseUrl}{url}");
                var validateAccount = await _httpCLientService.GetAsync(baseUrl, url);

                var stream = await validateAccount.Content.ReadAsStringAsync();

                if (!validateAccount.IsSuccessStatusCode)
                {
                    throw new CustomException($"Error occured {stream}");
                }
                FullAccountInfoResponse? result = JsonConvert.DeserializeObject<FullAccountInfoResponse>(stream);
                if (result == null) return null;
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }
    }
}