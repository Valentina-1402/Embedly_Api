using OfficeOpenXml;
using Serilog;
using VirtualAccountPortal.Core.Dtos.GenratedAccount;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Helpers;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class AccountGeneratedService : IAccountGeneratedService
    {
        private readonly IVirtualAccountService _virtualAccountService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessenger _messenger;
        private readonly AppSettings _appSettings;
        private readonly AppDbContext _context;

        public AccountGeneratedService(IVirtualAccountService virtualAccountService, IUnitOfWork unitOfWork, IMessenger messenger, IOptions<AppSettings> options, AppDbContext context)
        {
            _virtualAccountService = virtualAccountService;
            _unitOfWork = unitOfWork;
            _messenger = messenger;
            _appSettings = options.Value;
            _context = context;
        }

        public async Task<ServiceResponse<GenerateAccountResponse>> GenerateVirtualAccount(GenerateAccountRequest request, Guid accountUserId, string username)
        {
            int maxAccount = _appSettings.MaxAccount;

            var response = new ServiceResponse<GenerateAccountResponse>();

            var getAccount = await _unitOfWork.AccountRepository.GetAll();

            if (getAccount is null)
            {
                response.Data = null;
                response.Message = "no account found";
                response.AddError(response.Message);
                return response;
            }
            Account getAcc = new();

            try
            {
                var getUser = await _unitOfWork.AccountUserRepository.Get(x => x.Id == accountUserId);

                if (getUser is null)
                {
                    response.Data = null;
                    response.Message = "no account found";
                    response.AddError(response.Message);
                    return response;
                }

                if (getUser.IsChildAccount == true)
                {
                    var getBranch = await _unitOfWork.BranchesRepository.Get(x => x.Email == username);
                    getAcc = await getAccount.Include(x => x.AccountUsers).Where(x => x.AccountUsers.Id == getBranch.AccountUserId).FirstAsync();
                }
                else
                {
                    getAcc = await getAccount.Include(x => x.AccountUsers).Where(x => x.AccountUsers.Id == accountUserId).FirstAsync();
                }

                var prefixConfigs = await _context.EmbedlyConfig.Where(x => x.ConfigKey == "Prefix").Select(x => x.ConfigValue).ToListAsync();

                if (prefixConfigs.Count == 0)
                {
                    response.Message = "No prefixes found in the EmbedlyConfig table.";
                    response.Data = null;
                    response.AddError(response.Message);
                    return response;
                }

                var sumAccount = await GetSumAccountForPrefix(prefixConfigs[0]);

                string newPrefix;

                if (sumAccount == maxAccount)
                {
                    newPrefix = prefixConfigs[0];
                    string usedPrefix = prefixConfigs[0];
                    prefixConfigs.RemoveAt(0); // Remove the used prefix from the list
                    await RemoveUsedPrefixConfig(usedPrefix); // Remove the used prefix from the EmbedlyConfig table
                    await SaveUsedPrefix(usedPrefix);
                }
                else
                {
                    newPrefix = prefixConfigs.FirstOrDefault();
                }

                Log.Information($"Method: GenerateVirtualAccount {JsonConvert.SerializeObject(request)}");

                if (!string.IsNullOrEmpty(request.FirstName) && !string.IsNullOrEmpty(request.LastName))
                {
                    request.BusinessName = $"{request.FirstName} {request.LastName}";
                }

                var genAccount = new CreateAccountRequest
                {
                    accountName = request.BusinessName,
                    accountPrefix = newPrefix,
                    CollectionAccountNo = getAcc.SterlingAccountNumber
                };

                Log.Information($"sending request to virtual account generation service {genAccount}");
                var newAccount = await _virtualAccountService.CreateAccount(genAccount);

                Log.Information($"response from virtual account generation service {JsonConvert.SerializeObject(newAccount)}");

                if (newAccount.data is null)
                {
                    response.Message = newAccount.message;
                    response.AddError(newAccount.message);
                    return response;
                }

                var saveAccount = new AccountGenerated
                {
                    AccountNumber = newAccount.data.accountNumber,
                    AccountUserId = accountUserId,
                    Name = request.BusinessName,
                    EmailAddress = request.EmailAddress,
                    PhoneNumber = request.PhoneNumber,
                    Prefix = newPrefix,
                    BusinessName = getAcc.BusinessName
                };

                Log.Information("about to add virtual account generated number");
                bool addGenAccount = await _unitOfWork.AccountGeneratedRepository.Add(saveAccount);

                if (!addGenAccount)
                {
                    response.Message = "unable to save genarated account number";
                    response.AddError(response.Message);
                    return response;
                }

                getAcc.AccountGeneratedCount = getAcc.AccountGeneratedCount + 1;
                await _unitOfWork.AccountRepository.Upsert(getAcc);
                await _unitOfWork.CompletedAsync(username);
                Log.Information("successfully saved virtual account generated number");

                string subject = $"{getAcc.BusinessName} Payment Invoice";
                string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.PaymentInvoice}");

                string body = signUpTemplate.Replace("{CustomerName}", genAccount.accountName)
                    .Replace("{DateCreated}", saveAccount.AddedDate.ToString("dd/MM/yyyy"))
                    .Replace("{BusinessName}", getAcc.BusinessName)
                    .Replace("{AccountNumber}", saveAccount.AccountNumber)
                    .Replace("{FirstName}", saveAccount.Name);

                await _messenger.SendEmail(saveAccount.EmailAddress == null ? getAcc.EmailAddress : saveAccount.EmailAddress, _appSettings.SourceEmailAddress, body, subject);

                var result = new GenerateAccountResponse
                {
                    AccountNumber = newAccount.data.accountNumber,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    BusinessName = getAcc.BusinessName,
                    PhoneNumber = request.PhoneNumber,
                    EmailAddress = request.EmailAddress
                };

                response.Data = result;
                response.Message = newAccount.message;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<List<GeneratedAccountResponse>>> GetAllAccountGeneratedByAccountUserId(Guid accountUserId)
        {
            try
            {
                var response = new ServiceResponse<List<GeneratedAccountResponse>>();
                var getUserAccount = await _unitOfWork.AccountUserRepository.Get(x => x.Id == accountUserId);

                if (getUserAccount == null)
                {
                    response.Message = "account not found";
                    response.AddError(response.Message);
                    return response;
                }

                List<AccountGenerated> getAllAccountGenerated = new();
                if (getUserAccount.IsCooperateAdmin == true && getUserAccount.IsChildAccount == false)
                {
                    var getPrefix = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == getUserAccount.Id);

                    getAllAccountGenerated = await _unitOfWork.AccountGeneratedRepository.GetAll(x => x.BusinessName == getPrefix.BusinessName);
                }
                else
                {
                    getAllAccountGenerated = await _unitOfWork.AccountGeneratedRepository.GetAll(x => x.AccountUserId == accountUserId);
                }

                if (getAllAccountGenerated == null)
                {
                    response.Message = "account not found";
                    response.AddError(response.Message);
                    return response;
                }
                var result = new List<GeneratedAccountResponse>();

                foreach (var item in getAllAccountGenerated)
                {
                    var account = new GeneratedAccountResponse
                    {
                        Id = item.Id,
                        BusinessName = item.Name,
                        DateCreated = item.AddedDate,
                        AccountNumber = item.AccountNumber,
                        PhoneNumber = item.PhoneNumber,
                        Email = item.EmailAddress
                    };
                    result.Add(account);
                }

                response.Data = result;
                response.Message = "success";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> GenerateBulkAccount(IFormFile file, Guid accountUserId, string username)
        {
            var result = new ServiceResponse<string>();
            var getAccount = await _unitOfWork.AccountRepository.GetAll();
            Account getAcc = new();

            var getUser = await _unitOfWork.AccountUserRepository.Get(x => x.Id == accountUserId);
            if (getUser is null)
            {
                result.Message = "no account found";
                result.Data = result.Message;
                result.AddError(result.Data);
                return result;
            }

            var convertFile = await ConvertIFormFileToObject(file);

            var accountRequest = new List<CreateAccountRequest>();

            try
            {
                if (getUser.IsChildAccount == true)
                {
                    var getBranch = await _unitOfWork.BranchesRepository.Get(x => x.Email == username);
                    getAcc = await getAccount.Include(x => x.AccountUsers).Where(x => x.AccountUsers.Id == getBranch.AccountUserId).FirstAsync();
                }
                else
                {
                    getAcc = await getAccount.Include(x => x.AccountUsers).Where(x => x.AccountUsers.Id == accountUserId).FirstAsync();
                }

                foreach (var item in convertFile)
                {
                    var genAccount = new CreateAccountRequest
                    {
                        accountName = item.Name,
                        accountPrefix = item.Prefix,
                        CollectionAccountNo = getAcc.SterlingAccountNumber
                    };
                    accountRequest.Add(genAccount);
                }
                Log.Information($"sending request to virtual account generation service {JsonConvert.SerializeObject(accountRequest)}");
                var newAccount = await _virtualAccountService.CreateMultipleAccount(accountRequest);

                Log.Information($"response from virtual account generation service {JsonConvert.SerializeObject(newAccount)}");

                var addRange = new List<AccountGenerated>();

                for (int i = 0; i < Math.Min(convertFile.Count, newAccount.data.Length); i++)
                {
                    var item2 = convertFile[i];
                    var item = newAccount.data[i];

                    var saveAccount = new AccountGenerated
                    {
                        AccountNumber = item.accountNumber,
                        AccountUserId = accountUserId,
                        Name = item.accountName,
                        EmailAddress = item2.EmailAddress,
                        PhoneNumber = item2.PhoneNumber,
                        Prefix = item2.Prefix,
                        BusinessName = getAcc.BusinessName
                    };

                    addRange.Add(saveAccount);
                }

                getAcc.AccountGeneratedCount += addRange.Count;

                await _unitOfWork.AccountRepository.Upsert(getAcc);
                await _unitOfWork.AccountGeneratedRepository.AddRange(addRange);
                await _unitOfWork.CompletedAsync(username);

                foreach (var item in addRange)
                {
                    string subject = $"{getAcc.BusinessName} Payment Invoice";
                    string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.PaymentInvoice}");

                    string body = signUpTemplate.Replace("{CustomerName}", item.Name)
                        .Replace("{DateCreated}", item.AddedDate.ToString("dd/MM/yyyy"))
                        .Replace("{BusinessName}", getAcc.BusinessName)
                        .Replace("{AccountNumber}", item.AccountNumber)
                        .Replace("{FirstName}", item.Name);

                    await _messenger.SendEmail(item.EmailAddress == null ? getAcc.EmailAddress : item.EmailAddress, _appSettings.SourceEmailAddress, body, subject);
                }
                var convertList = Base64Helper.ConvertListToBase64(addRange);

                var attach = Base64Helper.ConvertBase64ToExcel(convertList);

                string signUpTemplate2 = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.PaymentInvoiceBulk}");

                string body2 = signUpTemplate2.Replace("{BusinessName}", getAcc.BusinessName);
                string subject2 = $"{getAcc.BusinessName} Payment Invoice";

                await _messenger.SendEmail(getAcc.EmailAddress, _appSettings.SourceEmailAddress, body2, subject2, _appSettings.CcEmailAddress, attach, "Payment Invoice");

                result.Data = "Accounts generated successfully";
                result.Message = "success";

                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetTransactionByAccountNumberResponse>> GetTransactionByAccountNumber(GetTransactionByAccountNumber request)
        {
            var response = new ServiceResponse<GetTransactionByAccountNumberResponse>();
            try
            {
                var getTrans = await _virtualAccountService.GetTransactionByAccountNumber(request.AccountNumber, request.Skip, request.Take);

                if (getTrans.code == 200)
                {
                    response.Data = getTrans;
                    response.Message = getTrans.message;
                    Log.Information(JsonConvert.SerializeObject(response.Data));
                    return response;
                }

                response.Data = getTrans;
                response.AddError(response.Message);
                response.Message = getTrans.message;
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetTransactionsByDate>> GetTransactionsByDate(GetTransactionsByDateRequest request)
        {
            var response = new ServiceResponse<GetTransactionsByDate>();
            try
            {
                var getTrans = await _virtualAccountService.GetTransactionsByDate(request.StartDate, request.EndDate, request.Skip, request.Take);

                Log.Information($"Method GetTransactionsByDate: {JsonConvert.SerializeObject(getTrans)}");

                if (getTrans.code != 200)
                {
                    response.Data = getTrans;
                    response.Message = getTrans.message;
                    response.AddError(response.Message);
                    return response;
                }

                response.Data = getTrans;
                response.Message = getTrans.message;
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<List<AccountGenerated>> ConvertIFormFileToObject(IFormFile excelFile)
        {
            List<AccountGenerated> result = new();
            int maxAccount = _appSettings.MaxAccount;
            using (var stream = new MemoryStream())
            {
                excelFile.CopyTo(stream);
                using var package = new ExcelPackage(stream);
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                var worksheet = package.Workbook.Worksheets[0]; // Assuming data is in the first sheet

                var prefixConfigs = await _context.EmbedlyConfig.Where(x => x.ConfigKey == "Prefix").Select(x => x.ConfigValue).ToListAsync();

                // Get the list of prefixes from the EmbedlyConfig table

                if (prefixConfigs.Count == 0)
                {
                    throw new CustomException("No prefixes found in the EmbedlyConfig table.");
                }

                var sumAccount = await GetSumAccountForPrefix(prefixConfigs[0]);

                // Check if the worksheet is not null and has at least one row of data
                if (worksheet != null && worksheet.Dimension?.Rows > 1)
                {
                    //int rowCount = worksheet.Dimension.End.Row - 1; // Total number of rows to process

                    string currentPrefix = prefixConfigs[0]; // Start with the first prefix

                    // Loop through rows starting from 2nd row (assuming the first row is header)
                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        // Check if all columns in the current row are null or empty
                        if (worksheet.Cells[row, 1, row, worksheet.Dimension.End.Column].All(c => string.IsNullOrWhiteSpace(c.Text)))
                        {
                            // Exit the loop if an empty row is encountered
                            break;
                        }

                        AccountGenerated obj = new()
                        {
                            Name = worksheet.Cells[row, 1].Value?.ToString(),
                            PhoneNumber = worksheet.Cells[row, 2].Value?.ToString(),
                            EmailAddress = worksheet.Cells[row, 3].Value?.ToString(),
                            Prefix = currentPrefix,
                            // Add other property assignments as needed
                        };

                        result.Add(obj);

                        // Increment sumAccount by one for each row processed
                        sumAccount++;

                        // Check if sumAccount equals maxAccount
                        if (sumAccount == maxAccount)
                        {
                            // Remove the used prefix from the list and the EmbedlyConfig table
                            prefixConfigs.RemoveAt(0);
                            await RemoveUsedPrefixConfig(currentPrefix);
                            await SaveUsedPrefix(currentPrefix);

                            // Switch to the next prefix if available
                            if (prefixConfigs.Count > 0)
                            {
                                currentPrefix = prefixConfigs[0];
                                // Reset sumAccount based on the count retrieved from the database for the new prefix
                                sumAccount = await GetSumAccountForPrefix(currentPrefix);
                            }
                            else
                            {
                                // No more prefixes available
                                break;
                            }
                        }
                    }
                }
                else
                {
                    throw new CustomException("No data found in the Excel file.");
                }
            }

            return result;
        }

        public async Task<int> GetSumAccountForPrefix(string currentPrefix)
        {
            var count = await _context.AccountGenerated
                                     .Where(x => x.Prefix == currentPrefix)
                                     .CountAsync();

            return count;
        }

        private async Task SaveUsedPrefix(string usedPrefix)
        {
            var usedPrefixEntry = new UsedPrefix
            {
                Prefix = usedPrefix,
                UsedOn = DateTime.UtcNow
            };

            await _context.UsedPrefixes.AddAsync(usedPrefixEntry);
            await _context.SaveChangesAsync();
        }

        private async Task RemoveUsedPrefixConfig(string usedPrefix)
        {
            var prefixToRemove = await _context.EmbedlyConfig.FirstOrDefaultAsync(x => x.ConfigValue == usedPrefix);
            if (prefixToRemove != null)
            {
                _context.EmbedlyConfig.Remove(prefixToRemove);
                await _context.SaveChangesAsync();
            }
        }
    }
}