using DocumentFormat.OpenXml.Wordprocessing;
using Serilog;
using System.Net;
using VirtualAccountPortal.Core.Constants;
using VirtualAccountPortal.Core.Dtos;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Core.Services.Interfaces;
using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly AppSettings _appSettings;
        private readonly IMapper _mapper;
        private readonly IStaffAuthService _staffAuthService;
        private readonly AppDbContext _context;
        private readonly IMessenger _messenger;

        public AccountService(IUnitOfWork unitOfWork, IJwtService jwtService, IOptions<AppSettings> options, IMapper mapper, IStaffAuthService staffAuthService, AppDbContext context, IMessenger messenger)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _appSettings = options.Value;
            _mapper = mapper;
            _staffAuthService = staffAuthService;
            _context = context;
            _messenger = messenger;
        }

        public async Task<ServiceResponse<AccountUser>> GetAccountById(Guid accountUserId)
        {
            try
            {
                var response = new ServiceResponse<AccountUser>();

                var getAccount = await _unitOfWork.AccountUserRepository.Get(x => x.Id == accountUserId);

                if (getAccount is null) throw new CustomException("user not found");

                response.Data = getAccount;
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<Account> GetAccountByAccountId(Guid accountId)
        {
            try
            {
                var getAccount = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == accountId);

                if (getAccount is null) throw new CustomException("account not found");
                return getAccount;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> ApprovedPendingRequestAccountAprrover(ApprovePendingAccountRequestApprover request, string username, string clientId)
        {
            try
            {
                var response = new ServiceResponse<string>();

                var account = await GetAccountByAccountId(request.AccountUserId);

                var getUser = await _staffAuthService.GetUserByUserNameAsync(username);

                var token = new OneTokenRequest
                {
                    Token = request.Token,
                    UserName = getUser.Username
                };

                var autheticate = await _staffAuthService.AuthenticateSigninAsync(token);

                if (!autheticate.Data)
                {
                    response.Message = "unable to validate token";
                    response.AddError(response.Message);
                    Log.Error($"Method AuthenticateSigninAsynC: {autheticate}");
                    return response;
                }

                account.OnboardingStatus = OnboardingStatus.Completed.ToString();
                account.ApproverConfirmation = true;
                account.IsActive = true;
                account.ApproverEmail = username;

                await _unitOfWork.AccountRepository.Upsert(account);

                var getAdminUser = await _unitOfWork.AdminUserRepository.Get(x => x.Email.ToLower() == username);

                var audit = new InitiatorApproverAuditLog()
                {
                    Activity = "Approver approved setup request",
                    IsInitiator = false,
                    IsApprover = true,
                    User = $"{getAdminUser.Firstname} {getAdminUser.Lastname}",
                    IpAddress = clientId
                };
                await _unitOfWork.IInitiatorApproverRepository.Add(audit);
                await _unitOfWork.CompletedAsync(username);

                EmailTemplates? getTemplate = _context.EmailTemplates.Where(x => x.Id == _appSettings.EmailTemplatesCode.ApprovedProfile).FirstOrDefault();
                if (getTemplate == null)
                {
                    response.Message = "email template not found";
                    Log.Error(response.Message);
                }

                string body = getTemplate.Body.Replace("{BusinessName}", account.BusinessName).Replace("{ECollectWebsite}", _appSettings.EmailTemplatesCode.ECollectWebsite);

                string subject = getTemplate.Subject;

                await _messenger.SendEmail(account.EmailAddress, _appSettings.SourceEmailAddress, body, subject);

                response.Data = "Corporate approved successfully";
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> ApprovedPendingRequestAccountInitiator(ApprovePendingAccountRequestDto request, string username, string clientId)
        {
            try
            {
                Log.Information($"Method: ApprovedPendingRequestAccountInitiator {JsonConvert.SerializeObject(request)}");
                var response = new ServiceResponse<string>();

                var account = await GetAccountByAccountId(request.AccountUserId);

                var getUser = await _staffAuthService.GetUserByUserNameAsync(username);

                var token = new OneTokenRequest
                {
                    Token = request.Token,
                    UserName = getUser.Username
                };

                var autheticate = await _staffAuthService.AuthenticateSigninAsync(token);

                if (!autheticate.Data)
                {
                    response.Message = autheticate.Message;
                    response.AddError(response.Message);
                    return response;
                }

                var prefixConfig = await _context.EmbedlyConfig.Where(x => x.ConfigKey == "Prefix").FirstOrDefaultAsync();
                string currentPrefix = prefixConfig?.ConfigValue;

                account.OnboardingStatus = OnboardingStatus.Awaiting_Approval.ToString();
                account.InitiatorConfirmation = true;
                account.AssignedPrefix = currentPrefix;
                account.InitiatorEmail = username;

                await _unitOfWork.AccountRepository.Upsert(account);

                var getAdminUser = await _unitOfWork.AdminUserRepository.Get(x => x.Email.ToLower() == username);

                var audit = new InitiatorApproverAuditLog()
                {
                    Activity = "Initiator approved setup request",
                    IsInitiator = true,
                    IsApprover = false,
                    User = $"{getAdminUser.Firstname} {getAdminUser.Lastname}",
                    IpAddress = clientId
                };
                await _unitOfWork.IInitiatorApproverRepository.Add(audit);
                await _unitOfWork.CompletedAsync(username);

                response.Data = "Request submitted successfully";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> DeclinePendingRequestAccount(DeclinePendingAccountRequestDto request, string username, string clientId)
        {
            try
            {
                var response = new ServiceResponse<string>();

                var account = await GetAccountByAccountId(request.AccountUserId);

                account.OnboardingStatus = OnboardingStatus.Declined.ToString();
                account.InitiatorConfirmation = false;
                account.Reason = request.ReasonForRejection;
                account.IsReturned = true;
                account.RejectedByEmailInitiator = username;

                await _unitOfWork.AccountRepository.Upsert(account);

                var getAdminUser = await _unitOfWork.AdminUserRepository.Get(x => x.Email == username);

                var audit = new InitiatorApproverAuditLog()
                {
                    Activity = "Initiator declined setup request",
                    IsInitiator = true,
                    IsApprover = false,
                    User = $"{getAdminUser.Firstname} {getAdminUser.Lastname}",
                    IpAddress = clientId
                };

                await _unitOfWork.IInitiatorApproverRepository.Add(audit);
                await _unitOfWork.CompletedAsync(username);

                EmailTemplates? getTemplate = _context.EmailTemplates.Where(x => x.Id == _appSettings.EmailTemplatesCode.DelinedProfile).FirstOrDefault();
                if (getTemplate == null)
                {
                    response.Message = "email template not found";
                    Log.Error(response.Message);
                }

                string body = getTemplate.Body.Replace("{BusinessName}", account.BusinessName).Replace("{Reason}", request.ReasonForRejection);

                string subject = getTemplate.Subject;

                await _messenger.SendEmail(account.EmailAddress, _appSettings.SourceEmailAddress, body, subject);

                response.Data = "Profile rejected successfully";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> DeclinePendingRequestAccountApprover(DeclinePendingAccountRequestDto request, string username, string clientId)
        {
            try
            {
                var response = new ServiceResponse<string>();
                var account = await GetAccountByAccountId(request.AccountUserId);

                account.OnboardingStatus = OnboardingStatus.Declined.ToString();
                account.Reason = request.ReasonForRejection;
                account.IsReturned = true;
                account.RejectedByEmailApprover = username;

                await _unitOfWork.AccountRepository.Upsert(account);

                var getAdminUser = await _unitOfWork.AdminUserRepository.Get(x => x.Email == username);

                var audit = new InitiatorApproverAuditLog()
                {
                    Activity = "Approver declined setup request",
                    IsInitiator = false,
                    IsApprover = true,
                    User = $"{getAdminUser.Firstname} {getAdminUser.Lastname}",
                    IpAddress = clientId
                };
                await _unitOfWork.IInitiatorApproverRepository.Add(audit);
                await _unitOfWork.CompletedAsync(username);

                EmailTemplates? getTemplate = _context.EmailTemplates.Where(x => x.Id == _appSettings.EmailTemplatesCode.DelinedProfile).FirstOrDefault();
                if (getTemplate == null)
                {
                    response.Message = "email template not found";
                    Log.Error(response.Message);
                }

                string body = getTemplate.Body.Replace("{BusinessName}", account.BusinessName).Replace("{Reason}", request.ReasonForRejection);

                string subject = getTemplate.Subject;

                await _messenger.SendEmail(account.EmailAddress, _appSettings.SourceEmailAddress, body, subject);

                response.Data = "Profile rejected successfully";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<TokenRefreshResponse>> RefreshCustomerTokenAync(string username, TokenModel tokenModel)
        {
            if (_appSettings == null || _appSettings.JwtSettings == null)
            {
                return null;
            }

            var jwtSettings = _appSettings.JwtSettings;

            var result = new ServiceResponse<TokenRefreshResponse>();
            var response = new TokenRefreshResponse();

            string? accessToken = tokenModel.AccessToken;
            string? refreshToken = tokenModel.RefreshToken;

            var principal = _jwtService.DecodeToken(accessToken);
            if (principal == null)
            {
                response.RefreshToken = null;
                response.AccessToken = null;
                response.ResponseCode = HttpStatusCode.BadRequest;
                response.ResponseDescription = AccountErrorConstants.ErrorMessage007;

                result.Data = response;
                return result;
            }

            var user = await GetAccountById(principal.Id);

            if (user == null || user.Data.RefreshToken != refreshToken || user.Data.RefreshTokenExpiryTime <= DateTime.Now)
            {
                response.RefreshToken = null;
                response.AccessToken = null;
                response.ResponseCode = HttpStatusCode.BadRequest;
                response.ResponseDescription = AccountErrorConstants.ErrorMessage007;
                result.AddError(response.ResponseDescription);
                result.Data = response;
                return result;
            }

            var userClaimMapperModel = new AccountUser();
            var claimUser = _mapper.Map<AccountUser, NewUserDto>(user.Data);
            var claims = userClaimMapperModel.UserClaimMapper(claimUser);

            //Setup user claims for token refresh
            var claimsIdentity = CreateClaims(claims);
            var newAccessToken = _jwtService.GenerateToken(user.Data.Id.ToString(), claimsIdentity, username);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.Data.RefreshToken = newRefreshToken;

            await _unitOfWork.AccountUserRepository.Upsert(user.Data);
            await _unitOfWork.CompletedAsync(username);

            response.RefreshToken = newRefreshToken;
            response.AccessToken = newAccessToken;
            response.ResponseCode = HttpStatusCode.OK;
            response.ResponseDescription = AccountErrorConstants.ErrorMessage006;

            result.Data = response;

            return result;
        }

        public Dictionary<string, object> CreateClaims(UserClaims model)
        {
            Dictionary<string, object> claimsIdentity = new()
            {
                //{"AccountUserId", model.Id},
                {"userName", model.Username },
                {"email", model.Email },
                {"isInitiator", model.IsInitiator },
                {"isApprover", model.IsAppover },
                {"isAdmin", model.IsAdmin },
                {"isActive", model.IsActive },
                {"isCooperateAdmin", model.IsCooperateAdmin },
                {"isCooperateViewer", model.IsCooperateViewer },
                {"sessionActivated", model.LastLoginActivity }
                //new Claim("ClientIp", model.ClientIp.ToString()),
            };

            return claimsIdentity;
        }

        //    public async Task<NameEnquiryResponse> NameEnquiry(string accountNumber)
        //    {
        //        NameEnquiryResponse response = new();

        //        try
        //        {
        //            var getAccountDetail = await _unitOfWork.AccountGeneratedRepository.Get(x => x.AccountNumber == accountNumber);

        //            if (getAccountDetail is null)
        //            {
        //                response.Error = HttpStatusCode.BadRequest;
        //                response.Message = "account not found";
        //                response.IsSuccess = false;
        //                response.Content = null;
        //                return response;
        //            }
        //            var getMerchantDetail = await _unitOfWork.AccountRepository.Get(x => x.BusinessName == getAccountDetail.BusinessName);
        //            response.Content.MerchantName = getAccountDetail.BusinessName;
        //            response.Content.AccountNumber = getMerchantDetail.SterlingAccountNumber;
        //            response.Content.EmailAddress = getMerchantDetail.EmailAddress;
        //            response.Content.AccountName =
        //        }
        //        catch (Exception)
        //        {
        //            throw;
        //        }
        //    }
    }
}