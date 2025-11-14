using Azure;
using Serilog;
using System.Data;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Helpers;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class BranchService : IBranchService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOtpService _OtpService;
        private readonly UserManager<AccountUser> _userManager;
        private readonly IMessenger _messenger;
        private readonly AppSettings _appSettings;
        private readonly AppDbContext _context;

        public BranchService(IUnitOfWork unitOfWork, IOtpService otpService, UserManager<AccountUser> userManager, IMessenger messenger, IOptions<AppSettings> options, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _OtpService = otpService;
            _userManager = userManager;
            _messenger = messenger;
            _appSettings = options.Value;
            _context = context;
        }

        public async Task<ServiceResponse<string>> CreateBranch(CreateBranchDto request, string username)
        {
            Log.Information($"Method CreateBranch {JsonConvert.SerializeObject(request)}");

            var response = new ServiceResponse<string>();
            try
            {
                var getAccount = await _unitOfWork.AccountUserRepository.Get(x => x.Id == request.AccountUserId);
                var getCompany = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == request.AccountUserId);

                var getBranches = await _unitOfWork.BranchRoleRepository.GetAll();

                var getUserRole = await getBranches.Include(x => x.Branch).Include(x => x.Role).Where(x => x.Branch.Email == request.Email && x.IsActive).FirstOrDefaultAsync();

                if (getUserRole is not null)
                {
                    response.Message = "user already exists";
                    response.AddError(response.Message);
                    return response;
                }

                if (getAccount == null)
                {
                    response.AddError($"No account found for this {request.AccountUserId}");
                    return response;
                }
                Branch branch = new()
                {
                    AccountUserId = request.AccountUserId,
                    AddedDate = DateTime.UtcNow,
                    BranchName = request.BranchName,
                    Email = request.Email,
                    NotificationType = request.NotificationType,
                    IsActive = true,
                    PhoneNumber = request.PhoneNumber,
                    Prefix = getCompany.AssignedPrefix,
                    User = getAccount
                };

                await _unitOfWork.BranchesRepository.Add(branch);
                var roles = await _unitOfWork.RoleRepository.GetAll();
                if (!roles.Any())
                {
                    Log.Error("No roles found in table");
                    response.AddError("unable to assign role to user");
                    return response;
                }

                var role = await roles.FirstOrDefaultAsync(x => x.Id == request.RoleId);

                var branchRole = new BranchRoles
                {
                    AddedDate = DateTime.UtcNow,
                    AssignedBy = getAccount.Email,
                    RoleId = role.Id,
                    BranchId = branch.Id
                };

                await _unitOfWork.BranchRoleRepository.Add(branchRole);

                string password = HashHelper.GenerateRandomAlphanumericString(10);
                string hashedPassword = HashHelper.ComputeSha256Hash(password);

                var user = new AccountUser
                {
                    EmailAddress = request.Email,
                    IsActive = true,
                    Password = hashedPassword,
                    DateCreated = DateTime.UtcNow,
                    IsFirstTimeLogin = true,
                    PhoneNumber = request.PhoneNumber,
                    Avatar = getAccount.Avatar,
                    PasswordHash = password,
                    EmailConfirmed = true,
                    Email = request.Email,
                    IsChildAccount = true,
                    IsCooperateAdmin = true,
                    UserName = string.IsNullOrEmpty(request.Email) ? request.PhoneNumber : request.Email
                };

                //if (role.Name.Replace(" ", "_") == CustomerRole.Coorperate_Viewer.ToString())
                //{
                //    user.IsCooperateViewer = true;
                //}

                user.LockoutEnabled = false;
                var result = await _userManager.CreateAsync(user, password);
                await _unitOfWork.CompletedAsync(username);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description);

                    foreach (var item in errors)
                    {
                        response.AddError(item);
                    }

                    return response;
                }

                EmailTemplates? getTemplate = _context.EmailTemplates.Where(x => x.Id == _appSettings.EmailTemplatesCode.BranchAdded).FirstOrDefault();
                if (getTemplate == null)
                {
                    response.Message = "email template not found";
                    Log.Error(response.Message);
                }

                string subject = "Branch Added";
                string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.BranchAdded}");
                string emailBody = signUpTemplate.Replace("{BranchName}", request.BranchName).Replace("{Email}", request.Email).Replace("{Password}", password).Replace("{eCollectWebsite}", _appSettings.EmailTemplatesCode.ECollectWebsite).Replace("{BusinessName}", getCompany.BusinessName).Replace("{Role}", role.Name);

                if (request.NotificationType == NotificationType.sms)
                {
                    emailBody = $"Dear {request.BranchName},\r\n\r\n\r\n\r\nYou have been added by {getCompany.BusinessName} as a {role.Name} on Sterling eCollect. Kindly log in with the details below \r\n\r\n\r\n\r\n Username: {request.Email}\r\n\r\nPassword: {password}";
                    await _messenger.SendSms(emailBody, request.PhoneNumber);
                }

                await _messenger.SendEmail(request.Email, _appSettings.SourceEmailAddress, emailBody, subject);

                response.Data = result.Succeeded.ToString();
                response.Message = "Branch added successfully";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<List<GetBranchDto>>> GetBranchByAccountUserId(Guid accountUserId)
        {
            Log.Information($"Method GetBranchByAccountUserId {accountUserId}");

            var response = new ServiceResponse<List<GetBranchDto>>();
            try
            {
                var result = new List<GetBranchDto>();

                var getBranches = await _unitOfWork.BranchRoleRepository.GetAll();

                var getRole = getBranches.Include(x => x.Branch).Include(x => x.Role).Where(x => x.Branch.User.Id == accountUserId && x.IsActive);

                if (getBranches == null) return response;
                foreach (var item in getRole)
                {
                    var branch = new GetBranchDto
                    {
                        Id = item.Branch.Id,
                        AccountId = item.Branch.AccountUserId,
                        BranchName = item.Branch.BranchName,
                        Email = item.Branch.Email,
                        PhoneNumber = item.Branch.PhoneNumber,
                        RoleId = item.Role.Id
                    };
                    result.Add(branch);
                }

                response.Data = result;
                response.Message = "success";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<GetBranchDto>> GetBranchById(Guid id)
        {
            Log.Information($"Method GetBranchById {id}");
            var response = new ServiceResponse<GetBranchDto>();
            try
            {
                var getbranch = await _unitOfWork.BranchesRepository.Get(x => x.Id == id);
                var getRole = await _unitOfWork.BranchRoleRepository.Get(x => x.Branch.Id == getbranch.Id);

                if (getbranch == null) return response;

                var result = new GetBranchDto
                {
                    Id = getbranch.Id,
                    AccountId = getbranch.AccountUserId,
                    BranchName = getbranch.BranchName,
                    PhoneNumber = getbranch.PhoneNumber,
                    Email = getbranch.Email,
                    RoleId = getRole.Id,
                    Prefix = getbranch.Prefix
                };

                response.Data = result;
                response.Message = "success";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<bool>> UpdateBranchRole(UpdateBranchRole request, string username)
        {
            Log.Information($"Method UpdateBranchRole {JsonConvert.SerializeObject(request)}");

            var response = new ServiceResponse<bool>();
            try
            {
                var getBranches = await _unitOfWork.BranchRoleRepository.GetAll();

                var getUserRole = await getBranches.Include(x => x.Branch).Include(x => x.Role).Where(x => x.Branch.Id == request.BranchId && x.IsActive).FirstOrDefaultAsync();

                if (getUserRole == null)
                {
                    return response;
                }
                var getUser = await _unitOfWork.AccountUserRepository.Get(x => x.Email == getUserRole.Branch.Email);
                if (getUser == null)
                {
                    response.Message = "user with role not found";
                    response.Data = false;
                    return response;
                }
                var getRoles = await _unitOfWork.RoleRepository.Get(x => x.Id == request.RoleId);

                if (getRoles == null)
                {
                    response.Message = "role does not exist";
                    response.Data = false;
                    return response;
                }

                getUserRole.RoleId = request.RoleId;
                getUserRole.ModifiedDate = DateTime.UtcNow;

                if (getRoles.Name.Replace(" ", "_") == CustomerRole.Coorperate_Admin.ToString())
                {
                    getUser.IsCooperateAdmin = true;
                    getUser.IsCooperateViewer = false;
                    getUser.DateLastUpdated = DateTime.UtcNow;
                }
                else
                {
                    getUser.IsCooperateViewer = true;
                    getUser.IsCooperateAdmin = false;
                    getUser.DateLastUpdated = DateTime.UtcNow;
                }

                await _unitOfWork.AccountUserRepository.Upsert(getUser);

                var res = await _unitOfWork.BranchRoleRepository.Upsert(getUserRole);
                await _unitOfWork.CompletedAsync(username);

                if (res)
                {
                    response.Data = true;
                    response.Message = "Branch role updated successfully";
                    return response;
                }
                response.Data = false;
                response.Message = "Unable to update branch role";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<bool>> DeleteBranchRole(UpdateBranchRole request, string username)
        {
            Log.Information($"Method DeleteBranchRole {JsonConvert.SerializeObject(request)}");

            var response = new ServiceResponse<bool>();
            try
            {
                var getBranches = await _unitOfWork.BranchRoleRepository.GetAll();

                var getUserRole = await getBranches.Include(x => x.Branch).Include(x => x.Role).Where(x => x.Branch.Id == request.BranchId && x.IsActive).FirstOrDefaultAsync();

                if (getUserRole == null)
                {
                    return response;
                }
                var getRoles = await _unitOfWork.RoleRepository.Get(x => x.Id == request.RoleId);

                if (getRoles == null)
                {
                    response.Message = "role does not exist";
                    response.Data = false;
                    return response;
                }

                getUserRole.ModifiedDate = DateTime.UtcNow;
                getUserRole.DeletedDate = DateTime.UtcNow;
                getUserRole.IsActive = false;
                getUserRole.IsDeleted = true;

                var getUser = await _unitOfWork.AccountUserRepository.Get(x => x.Email == getUserRole.Branch.Email);
                var getBranch = await _unitOfWork.BranchesRepository.Get(x => x.Id == request.BranchId);

                if (getRoles.Name.Replace(" ", "_") == CustomerRole.Coorperate_Admin.ToString())
                {
                    getUser.IsCooperateAdmin = false;
                    getUser.IsCooperateViewer = false;
                    getUser.IsActive = false;
                    getUser.DateLastUpdated = DateTime.UtcNow;
                }
                else
                {
                    getUser.IsCooperateViewer = false;
                    getUser.IsCooperateAdmin = false;
                    getUser.IsActive = false;
                    getUser.DateLastUpdated = DateTime.UtcNow;
                }

                getBranch.IsDeleted = true;
                getBranch.DeletedDate = DateTime.UtcNow;
                getBranch.ModifiedDate = DateTime.UtcNow;
                getBranch.IsActive = false;

                await _unitOfWork.BranchesRepository.Upsert(getBranch);
                await _unitOfWork.AccountUserRepository.Upsert(getUser);

                var res = await _unitOfWork.BranchRoleRepository.Upsert(getUserRole);
                await _unitOfWork.CompletedAsync(username);

                if (res)
                {
                    response.Data = true;
                    response.Message = "Branch role deleted successfully";
                    return response;
                }
                response.Data = false;
                response.Message = "Unable to delete branch role";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }
    }
}