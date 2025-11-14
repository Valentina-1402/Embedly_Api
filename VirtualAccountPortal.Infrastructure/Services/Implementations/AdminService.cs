using Serilog;
using System.Security.Principal;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Pagination;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVirtualAccountService _virtualAccountService;

        public AdminService(IUnitOfWork unitOfWork, IVirtualAccountService virtualAccountService)
        {
            _unitOfWork = unitOfWork;
            _virtualAccountService = virtualAccountService;
        }

        public async Task<ServiceResponse<PaginatedList<GetPendingRequestDto>>> GetPendingRequestAsync(BaseQueryModel model)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.OnboardingStatus == OnboardingStatus.Awaiting_Verification.ToString());

                if (getPendingAcc == null) throw new CustomException("No pending request");

                var res = new ServiceResponse<PaginatedList<GetPendingRequestDto>>();

                var response = new List<GetPendingRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetPendingRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        RequestDate = (DateTime)item.ModifiedDate,
                        Status = item.OnboardingStatus.ToString(),
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate,
                        SterlingAccountNumber = item.SterlingAccountNumber
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.RequestDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetPendingRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetApprovedRequestDto>>> GetApprovedRequestAsync(BaseQueryModel model, string username)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.OnboardingStatus == OnboardingStatus.Awaiting_Approval.ToString() && x.InitiatorConfirmation == true && x.InitiatorEmail == username);

                if (getPendingAcc == null) throw new CustomException("No new appoval request");

                var res = new ServiceResponse<PaginatedList<GetApprovedRequestDto>>();

                var response = new List<GetApprovedRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetApprovedRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        ApprovalDate = (DateTime)item.ModifiedDate,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        Status = item.InitiatorConfirmation == true ? "Confirmed" : "Awaiting confirmation",
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate,
                        AccountNumber = item.SterlingAccountNumber,
                        AssignedPrefix = item.AssignedPrefix
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.ApprovalDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetApprovedRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetReturnedRequestDto>>> GetReturnedRequestAsync(BaseQueryModel model, string username)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.IsReturned == true && x.RejectedByEmailInitiator == username);

                if (getPendingAcc == null) throw new CustomException("No new returned request");

                var res = new ServiceResponse<PaginatedList<GetReturnedRequestDto>>();

                var response = new List<GetReturnedRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetReturnedRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        ReturnedDate = (DateTime)item.ModifiedDate,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        Reason = item.Reason,
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.ReturnedDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetReturnedRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetPendingRequestDto>>> GetPendingRequestApproverAsync(BaseQueryModel model)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();
                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.OnboardingStatus == OnboardingStatus.Awaiting_Approval.ToString());

                if (getPendingAcc == null) throw new CustomException("No pending request");

                var res = new ServiceResponse<PaginatedList<GetPendingRequestDto>>();

                var response = new List<GetPendingRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetPendingRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        RequestDate = (DateTime)item.ModifiedDate,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        Status = item.OnboardingStatus.ToString(),
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate,
                        AccountNumber = item.SterlingAccountNumber,
                        Prefix = item.AssignedPrefix,
                        SterlingAccountNumber = item.SterlingAccountNumber
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.RequestDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetPendingRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetApprovedApproverRequestDto>>> GetApprovedApproverRequestAsync(BaseQueryModel model, string username)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.OnboardingStatus == OnboardingStatus.Completed.ToString() && x.ApproverEmail == username);

                if (getPendingAcc == null) throw new CustomException("No new appoval request");

                var res = new ServiceResponse<PaginatedList<GetApprovedApproverRequestDto>>();

                var response = new List<GetApprovedApproverRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetApprovedApproverRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        ApprovalDate = (DateTime)item.ModifiedDate,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        AssignedPrefix = item.AssignedPrefix,
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate,
                        AccountNumber = item.SterlingAccountNumber
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.ApprovalDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetApprovedApproverRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetReturnedRequestDto>>> GetReturnedRequestApproverAsync(BaseQueryModel model, string username)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getPendingAcc = query.Include(x => x.AccountUsers).Where(x => x.IsReturned == true || x.OnboardingStatus == OnboardingStatus.Declined.ToString() && x.RejectedByEmailApprover == username);

                if (getPendingAcc == null) throw new CustomException("No new returned request");

                var res = new ServiceResponse<PaginatedList<GetReturnedRequestDto>>();

                var response = new List<GetReturnedRequestDto>();

                foreach (var item in getPendingAcc)
                {
                    var account = new GetReturnedRequestDto
                    {
                        BusinessName = item.BusinessName,
                        EmailAddress = item.EmailAddress,
                        ReturnedDate = (DateTime)item.ModifiedDate,
                        Reason = item.Reason,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        OnboardingStatus = item.OnboardingStatus,
                        InitiatorConfirmation = item.InitiatorConfirmation,
                        ApproverConfirmation = item.ApproverConfirmation,
                        AddedDate = item.AddedDate,
                        AccountNumber = item.SterlingAccountNumber
                    };

                    response.Add(account);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.ReturnedDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getPendingAcc.Count();

                var paginatedList = new PaginatedList<GetReturnedRequestDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<AllPartnersDto>>> GetAllPartnerAsync(BaseQueryModel model)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getAllPartners = query.Include(x => x.AccountUsers).Where(x => x.OnboardingStatus == OnboardingStatus.Completed.ToString() && x.IsActive).ToList();

                if (getAllPartners is null) throw new CustomException("No partner is availabe");

                var res = new ServiceResponse<PaginatedList<AllPartnersDto>>();

                var response = new List<AllPartnersDto>();

                foreach (var item in getAllPartners)
                {
                    var partner = new AllPartnersDto
                    {
                        //add account generated count to account table
                        AccountGenerated = item.AccountGeneratedCount,
                        AccountId = item.Id,
                        BusinessName = item.BusinessName,
                        OnboardedDate = item.AddedDate,
                        PhoneNumber = item.AccountUsers.PhoneNumber,
                        AccountUserId = item.AccountUsers.Id,
                        Email = item.EmailAddress
                    };
                    response.Add(partner);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.OnboardedDate);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getAllPartners.Count;

                var paginatedList = new PaginatedList<AllPartnersDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<InitiatorApproverDto>>> GetAuditLogForInitiatorAndApprover(QueryModel model)
        {
            List<InitiatorApproverAuditLog> getAllLogs = new();
            try
            {
                if (model.Filter.ToLower() == "initiator")
                {
                    getAllLogs = await _unitOfWork.IInitiatorApproverRepository.GetAll(x => x.IsInitiator == true);
                }
                else if (model.Filter.ToLower() == "approver")
                {
                    getAllLogs = await _unitOfWork.IInitiatorApproverRepository.GetAll(x => x.IsApprover == true);
                }
                if (getAllLogs is null) throw new CustomException("No partner is availabe");

                var res = new ServiceResponse<PaginatedList<InitiatorApproverDto>>();

                var response = new List<InitiatorApproverDto>();

                foreach (var item in getAllLogs)
                {
                    var partner = new InitiatorApproverDto
                    {
                        //add account generated count to account table
                        Activity = item.Activity,
                        DateAdded = item.DateAdded,
                        Id = item.Id,
                        User = item.User,
                        IpAddress = item.IpAddress,
                        Role = item.IsInitiator == true ? "Initiator" : "Approver"
                    };
                    response.Add(partner);
                }

                if (!string.IsNullOrEmpty(model.Keyword.ToLower()))
                {
                    response.Where(x => x.User.Contains(model.Keyword) || x.Activity.Contains(model.Keyword));
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.DateAdded);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getAllLogs.Count;

                var paginatedList = new PaginatedList<InitiatorApproverDto>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetPartnerDetailsDto>> GetPartnerDetails(Guid acccountId)
        {
            try
            {
                var response = new ServiceResponse<GetPartnerDetailsDto>();

                var query = await _unitOfWork.AccountRepository.GetAll();

                var getAccount = await query.Include(x => x.AccountUsers).Where(x => x.Id == acccountId).FirstOrDefaultAsync();

                var getBranch = await _unitOfWork.BranchesRepository.GetAll(x => x.AccountUserId.Equals(getAccount.AccountUsers.Id));

                var getAccountGenerated = await _unitOfWork.AccountGeneratedRepository.GetAll(x => x.AccountUserId == getAccount.AccountUsers.Id);

                var result = new GetPartnerDetailsDto
                {
                    AccountGenerated = getAccountGenerated.Count,
                    AccountNumber = getAccount.SterlingAccountNumber,
                    AssignedPrefix = getAccount.AssignedPrefix,
                    BranchAdded = getBranch.Count,
                    BusinessName = getAccount.BusinessName,
                    EmailAddress = getAccount.EmailAddress,
                    OnboardingDate = getAccount.AddedDate
                };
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

        public async Task<ServiceResponse<AdminDashboardResponse>> GetAdminSummary()
        {
            try
            {
                var result = new ServiceResponse<AdminDashboardResponse>();
                var totalUsers = await _unitOfWork.AccountUserRepository.GetAll();
                var getActiveUsers = await _unitOfWork.AccountRepository.GetAll(x => x.OnboardingStatus == OnboardingStatus.Completed.ToString());
                //var getAccountGenerated = await _unitOfWork.AccountGeneratedRepository.GetAll();

                GetAllInflows totalInflows = await _virtualAccountService.GetAllInflows();
                GetAllAccountsCount getAllAccountsCount = await _virtualAccountService.GetAllAccountsCount();

                var response = new AdminDashboardResponse()
                {
                    AccountGenerated = getAllAccountsCount.data.accountsCount,
                    ActiveUsers = getActiveUsers.Count,
                    TotalInflows = totalInflows.data.totalInflows,
                    TotalUsers = totalUsers.Count()
                };

                result.Data = response;
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<PaginatedList<GetAllAccountGeneratedResponse>>> GetAccountGeneratedByAccountId(QueryModel model, Guid accountId)
        {
            try
            {
                var query = await _unitOfWork.AccountRepository.GetAll();

                var getAcc = query.Include(x => x.AccountUsers).Where(x => x.Id == accountId).FirstOrDefault();

                var getPrefix = getAcc.AssignedPrefix;

                var getAllAccounts = await _unitOfWork.AccountGeneratedRepository.GetAll(x => x.Prefix == getPrefix);

                if (getAllAccounts is null) throw new CustomException("No partner is availabe");

                var res = new ServiceResponse<PaginatedList<GetAllAccountGeneratedResponse>>();

                var response = new List<GetAllAccountGeneratedResponse>();

                foreach (var item in getAllAccounts)
                {
                    var partner = new GetAllAccountGeneratedResponse
                    {
                        DateAdded = item.AddedDate,
                        Name = item.Name,
                        Id = item.Id,
                        AccountNumber = item.AccountNumber
                    };
                    response.Add(partner);
                }

                var result = response.AsQueryable();

                result = result.OrderBy(x => x.DateAdded);
                var paginated = result.Paginate(model.PageIndex, model.PageSize).ToList();

                var count = getAllAccounts.Count;

                var paginatedList = new PaginatedList<GetAllAccountGeneratedResponse>(paginated, model.PageIndex, model.PageSize, count);
                res.Data = paginatedList;

                return res;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<GetInflowsByMonth>> GetInflowByMonths()
        {
            try
            {
                var result = new ServiceResponse<GetInflowsByMonth>();
                var response = await _virtualAccountService.GetInflowsByMonth();

                if (response.code == 200)
                {
                    result.Data = response;
                    result.Message = response.message;
                    return result;
                }

                result.Data = response;
                result.Message = response.message;
                result.AddError(response.message);
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<List<GetTopCustomerDto>>> AdminCardSummary(Query request)
        {
            var response = new ServiceResponse<List<GetTopCustomerDto>>();
            var result = new List<GetTopCustomerDto>();

            var getAllAccounts = await _unitOfWork.AccountRepository.GetAll();

            try
            {
                if (request.Filter == "1")
                {
                    var getTopBalance = await _virtualAccountService.GetCumulativeInflowByAccountNumber();
                    var groupInflows = getTopBalance.data.groupInflows.Take(5);
                    foreach (var item in groupInflows)
                    {
                        var getAccount = await getAllAccounts.Include(x => x.AccountUsers).Where(x => x.SterlingAccountNumber == item.accountNumber).FirstOrDefaultAsync();
                        if (getAccount == null)
                        {
                            continue;
                        }
                        var branches = await _unitOfWork.BranchesRepository.GetAll(x => x.AccountUserId == getAccount.AccountUsers.Id);
                        var topCustomer = new GetTopCustomerDto
                        {
                            AccountGenerated = (int)getAccount.AccountGeneratedCount,
                            AccountName = getAccount.BusinessName,
                            BranchesAdded = branches.Count,
                            Prefix = getAccount.AssignedPrefix,
                            TotalBalance = (decimal)item.totalAmount
                        };
                        result.Add(topCustomer);
                    }
                }
                if (request.Filter == "2")
                {
                    var query = await _unitOfWork.AccountRepository.GetAll();

                    var getTop = query.Include(x => x.AccountUsers).OrderByDescending(x => x.AccountGeneratedCount).Take(5).ToList();

                    foreach (var item in getTop)
                    {
                        var getBalance = await _virtualAccountService.GetInflowByAccountNumber(item.SterlingAccountNumber);
                        var branches = await _unitOfWork.BranchesRepository.GetAll(x => x.AccountUserId == item.AccountUsers.Id);

                        var topCustomer2 = new GetTopCustomerDto
                        {
                            AccountGenerated = (int)item.AccountGeneratedCount,
                            AccountName = item.BusinessName,
                            BranchesAdded = branches.Count,
                            Prefix = item.AssignedPrefix,
                            TotalBalance = getBalance.Data.data.totalInflows,
                        };
                        result.Add(topCustomer2);
                    }
                }
                else if (request.Filter == "3")
                {
                    var branches = await _unitOfWork.BranchesRepository.GetAll();

                    var distinctCounts = branches
                                       .AsEnumerable()
                                       .GroupBy(x => x.AccountUserId)
                                       .Select(group => new
                                       {
                                           AccountUserId = group.Key,
                                           Count = group.Count()
                                       })
                                       .OrderByDescending(result => result.Count)
                                       .Take(5)
                                       .ToList();

                    foreach (var item in distinctCounts)
                    {
                        var getAccount3 = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == item.AccountUserId);
                        if (getAccount3 == null)
                        {
                            continue;
                        }
                        var getBalance = await _virtualAccountService.GetInflowByAccountNumber(getAccount3.SterlingAccountNumber);

                        var branches2 = await _unitOfWork.BranchesRepository.GetAll(x => x.AccountUserId == item.AccountUserId);

                        var topCustomer2 = new GetTopCustomerDto
                        {
                            AccountGenerated = (int)getAccount3.AccountGeneratedCount,
                            AccountName = getAccount3.BusinessName,
                            BranchesAdded = branches2.Count,
                            Prefix = getAccount3.AssignedPrefix,
                            TotalBalance = getBalance.Data.data.totalInflows,
                        };

                        result.Add(topCustomer2);
                    }
                }

                response.Data = result;

                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }
    }
}