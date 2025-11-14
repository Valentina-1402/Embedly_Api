using DocumentFormat.OpenXml.Spreadsheet;
using Serilog;
using System.Net;
using VirtualAccountPortal.Core.Constants;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Helpers;
using VirtualAccountPortal.Shared.Utils;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<AccountUser> _userManager;
        private readonly IMapper _mapper;
        private readonly AppSettings _appSettings;
        private readonly IJwtService jwtService;
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly IMessenger _messenger;
        private readonly IVirtualAccountService _virtualAccountService;

        public UserService(UserManager<AccountUser> userManager, IMapper mapper, IOptions<AppSettings> options, IJwtService jwtService, AppDbContext context, IUnitOfWork unitOfWork, INotificationService notificationService, IMessenger messenger, IVirtualAccountService virtualAccountService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _appSettings = options.Value;
            this.jwtService = jwtService;
            _context = context;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _messenger = messenger;
            _virtualAccountService = virtualAccountService;
        }

        public async Task<ServiceResponse<bool>> AccountPhoneEmailVerificationAsync(ValidateOtpRequest validateOtp)
        {
            DateTime today = DateTime.UtcNow;
            var response = new ServiceResponse<bool>();
            var getExist = await _context.EmailTokens.FirstOrDefaultAsync(b => b.Email == validateOtp.Email.ToLower() && b.Token == validateOtp.OTP && b.ExpireDate > today);

            if (getExist != null)
            {
                response.Data = true;
                response.Message = "OTP Successfully Validated";
                _context.EmailTokens.Remove(getExist);
                await _context.SaveChangeAsync(validateOtp.Email);
                return response;
            }
            response.Data = false;
            response.Message = "Unable to Validate OTP";
            return response;
        }

        public async Task<ServiceResponse<BaseApiResponse>> AccountVerificationAsync(ValidateOtpRequest validateOtp, DateTime currentDateTime)
        {
            var response = new ServiceResponse<BaseApiResponse>();

            if (validateOtp is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.Email))
            {
                response.AddError("Enter a valid Phone number linked to your account");
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.OTP))
            {
                response.AddError("Enter the otp sent to your email or phone");
                return response;
            }

            //var verify = await _otpService.ValidateOtp(validateOtp);
            var validateToken = await AccountPhoneEmailVerificationAsync(validateOtp);
            if (validateToken.Data)
            {
                var userModel = await _userManager.Users.Where(x => x.EmailAddress == validateOtp.Email.ToLower()).FirstOrDefaultAsync();
                if (userModel == null)
                {
                    response.AddError(ErrorConstants.ErrorMessage008);
                    return response;
                }

                userModel.PhoneNumberConfirmed = true;
                userModel.EmailConfirmed = !string.IsNullOrEmpty(userModel.Email) ? true : false;
                userModel.DateLastUpdated = currentDateTime;
                //userModel.IsLogin = true;

                var model = await _userManager.UpdateAsync(userModel);
                if (model.Succeeded)
                {
                    var otpResponse = new BaseApiResponse
                    {
                        ResponseDescription = AccountErrorConstants.ErrorMessage006,
                        ResponseCode = HttpStatusCode.OK
                    };
                    response.Data = otpResponse;
                }
                else
                {
                    foreach (var item in model.Errors)
                    {
                        Log.Error(ErrorConstants.ErrorMessage002 + ", Error: " + item.Description);
                        response.AddError("Unable to validate otp, try again later");
                    }
                }

                return response;
            }
            Log.Error(ErrorConstants.ErrorMessage002);
            response.AddError("Unable to validate otp, try again later");
            return response;
        }

        public async Task<ServiceResponse<AuthenticateUserDto>> AuthenticateAsync(AuthenticateCredentialsDto model, DateTime currentDateTime)
        {
            if (_appSettings == null || _appSettings.JwtSettings == null)
            {
                return null;
            }

            var appSettings = _appSettings;

            var jwtSettings = appSettings.JwtSettings;

            var response = new ServiceResponse<AuthenticateUserDto>();

            var userValidation = new UserValidation();
            var userValidationAsQueryable = _context.UserValidations.AsQueryable();
            var currentTime = DateTime.UtcNow;

            if (model is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);

                return response;
            }

            if (string.IsNullOrEmpty(model.EmailAddress))
            {
                response.AddError(ErrorConstants.ErrorMessage005);

                return response;
            }

            var user = await _userManager.Users.Where(x => x.EmailAddress == model.EmailAddress.ToLower()).FirstOrDefaultAsync();
            if (user == null)
            {
                response.AddError(ErrorConstants.ErrorMessage008);

                return response;
            }

            if (user.AccessFailedCount == 3 || user.LockoutEnabled)
            {
                response.AddError(ErrorConstants.ErrorMessage025);
                return response;
            }

            var authenticationResult = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!authenticationResult)
            {
                user.AccessFailedCount++;
                user.DateLastUpdated = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
                response.AddError(ErrorConstants.ErrorMessage012);

                return response;
            }

            userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == model.EmailAddress.ToLower());
            if (userValidation == null)
            {
                var addUserValidation = new UserValidation
                {
                    EmailAddress = model.EmailAddress,
                    CreatedDate = DateTime.UtcNow,
                    ExpiresIn = DateTime.MinValue,
                };
                await _context.UserValidations.AddAsync(addUserValidation);
                await _context.SaveChangesAsync();
                userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == model.EmailAddress.ToLower());
            }

            if (userValidation.IsSessionActive && userValidation.ExpiresIn < currentTime || !userValidation.IsSessionActive && userValidation.ExpiresIn > currentTime)
            {
                userValidation = await _context.UserValidations.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == model.EmailAddress.ToLower());
                userValidation.IsSessionActive = false;
                await _context.SaveChangesAsync();
            }
            else if (userValidation.IsSessionActive)
            {
                response.AddError(AccountErrorConstants.ErrorMessage032);
                response.Message = AccountErrorConstants.ErrorMessage032;
                return response;
            }

            Dictionary<string, object> claims = new()
            {
                { "isActive", user.IsActive },
                { "email", user.Email.ToLower() },
                { "isCooperateAdmin", user.IsCooperateAdmin },
                { "isCooperateViewer", user.IsCooperateViewer },
                { "lastLoginActivity", currentDateTime.ToString() },
            };

            string? token = jwtService.GenerateToken(user.Id.ToString(), claims, model.EmailAddress);
            if (token == null)
            {
                response.Data = null;

                return response;
            }

            string refreshToken = jwtService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(jwtSettings.RefreshTokenExpiryInDays);
            user.LastSignInDate = currentDateTime;
            user.LockoutEnabled = false;
            user.AccessFailedCount = 0;
            var update = await _userManager.UpdateAsync(user);

            var mappedData = _mapper.Map<AccountUser, AuthenticateUserDto>(user);

            var getBusinessName = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == user.Id);

            if (getBusinessName is null)
            {
                var getBranch = await _unitOfWork.BranchesRepository.Get(x => x.Email == user.Email);
                getBusinessName = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == getBranch.AccountUserId);

                mappedData.BusinessName = getBusinessName.BusinessName;
                mappedData.OnboardingStatus = getBusinessName.OnboardingStatus;
                mappedData.AccountNumber = getBusinessName.SterlingAccountNumber;
            }
            else
            {
                mappedData.BusinessName = getBusinessName.BusinessName;
                mappedData.OnboardingStatus = getBusinessName.OnboardingStatus;
                mappedData.AccountNumber = getBusinessName.SterlingAccountNumber;
            }

            if (mappedData == null)
            {
                response.Data = null;

                return response;
            }

            mappedData.AccessToken = token;
            mappedData.RefreshToken = refreshToken;
            mappedData.DateCreated = user.DateCreated;
            mappedData.Avatar = user.Avatar;
            mappedData.RefreshTokenExpiryTime = user.RefreshTokenExpiryTime;
            mappedData.IsCoorperateAdmin = (bool)user.IsCooperateAdmin;
            mappedData.IsCoorperateViewer = (bool)user.IsCooperateViewer;
            mappedData.IsFirstTimeLogin = (bool)user.IsFirstTimeLogin;
            mappedData.IsChildAccount = user.IsChildAccount;
            mappedData.IsIntegratingPartner = user.IsIntegratingPartner;
            mappedData.AccountId = getBusinessName.Id;

            if (user.IsChildAccount == true && user.IsFirstTimeLogin == true)
            {
                mappedData.IsFirstTimeLogin = true;
            }

            response.Data = mappedData;

            var userItem = _mapper.Map<NewUserDto>(user);
            if (getBusinessName == null)
            {
                userItem.BusinessName = getBusinessName.BusinessName;
            }
            else
            {
                userItem.BusinessName = getBusinessName.BusinessName;
            }

            await _notificationService.SendActivationOtpAsync(userItem, currentDateTime);

            return response;
        }

        public async Task<ServiceResponse<AuthenticateUserDto>> RegisterAsync(RegisterUserDto request, DateTime currentDateTime)
        {
            var response = new ServiceResponse<AuthenticateUserDto>();
            var appSettings = _appSettings;

            var jwtSettings = appSettings.JwtSettings;

            var userValidation = new UserValidation();
            var userValidationAsQueryable = _context.UserValidations.AsQueryable();

            using AppDbContext context = new();
            using var transaction = context.Database.BeginTransaction();
            try
            {
                if (request is null)
                {
                    response.Message = ErrorConstants.ErrorMessage001;
                    response.AddError(ErrorConstants.ErrorMessage001);
                }

                var existingUser = await _userManager.Users.Where(x => x.EmailAddress.ToLower() == request.Email.ToLower()).FirstOrDefaultAsync();
                if (existingUser != null)
                {
                    response.Message = ErrorConstants.ErrorMessage017;
                    response.AddError(ErrorConstants.ErrorMessage017);
                }
                if (string.IsNullOrEmpty(request.Password))
                {
                    response.Message = ErrorConstants.ErrorMessage009;
                    response.AddError(ErrorConstants.ErrorMessage009);
                }
                if (response.HasError)
                {
                    return response;
                }

                var user = new AccountUser
                {
                    PasswordHash = request.Password,
                    PhoneNumber = request.PhoneNumber,
                    Password = HashHelper.ComputeSha256Hash(request.Password),
                    IsActive = true,
                    IsAccountValid = true,
                    EmailAddress = request.Email.ToLower(),
                    Email = request.Email.ToLower(),
                    IsCooperateAdmin = true,
                    Id = Guid.NewGuid(),
                    LockoutEnabled = false,
                    IsFirstTimeLogin = false,
                    IsIntegratingPartner = request.IsIntegratedPartner,
                    UserName = string.IsNullOrEmpty(request.Email) ? request.PhoneNumber : request.Email
                };
                Dictionary<string, object> claims = new()
            {
                { "id", user.Id },
                { "isActive", user.IsActive },
                { "emailAddress", user.EmailAddress.ToLower() },
                { "isCooperateAdmin", user.IsCooperateAdmin },
                { "isCooperateViewer", user.IsCooperateViewer },
                { "lastLoginActivity", currentDateTime.ToString() }
            };

                user.DateCreated = currentDateTime;

                userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == request.Email.ToLower());
                if (userValidation == null)
                {
                    var addUserValidation = new UserValidation
                    {
                        EmailAddress = request.Email,
                        CreatedDate = DateTime.UtcNow,
                        ExpiresIn = DateTime.MinValue,
                    };
                    await _context.UserValidations.AddAsync(addUserValidation);
                    await _context.SaveChangesAsync();
                    userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == request.Email.ToLower());
                }

                string? token = jwtService.GenerateToken(user.Id.ToString(), claims, request.Email);
                if (token == null)
                {
                    response.Data = null;

                    return response;
                }

                string refreshToken = jwtService.GenerateRefreshToken();

                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(jwtSettings.RefreshTokenExpiryInDays);
                user.LastSignInDate = currentDateTime;
                user.IsFirstTimeLogin = false;

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(e => e.Description);

                    foreach (var item in errors)
                    {
                        response.AddError(item);
                    }

                    return response;
                }

                var account = new Account
                {
                    AddedDate = currentDateTime,
                    ApiKey = request.ApiKey,
                    BusinessCategory = request.BusinessCategory,
                    EmailAddress = request.Email.ToLower(),
                    FundsTransferUrl = request.FundsTransferUrl,
                    NameEnquiryUrl = request.NameEnquiryUrl,
                    BusinessName = request.BusinessName,
                    OnboardingStatus = OnboardingStatus.Completed.ToString(),
                    IsIntegratedPartner = request.IsIntegratedPartner,
                    SterlingAccountNumber = request.SterlingAccount,
                    IsActive = true,
                    AccountUsers = user
                };
                await _unitOfWork.AccountRepository.Add(account);

                var mappedUser = _mapper.Map<AuthenticateUserDto>(user);
                mappedUser.AccessToken = token;
                mappedUser.RefreshToken = user.RefreshToken;
                mappedUser.BusinessName = account.BusinessName;
                mappedUser.OnboardingStatus = account.OnboardingStatus;
                mappedUser.RefreshTokenExpiryTime = user.RefreshTokenExpiryTime;
                mappedUser.AccountNumber = account.SterlingAccountNumber;

                response.Data = mappedUser;
                await _unitOfWork.CompletedAsync(request.Email);

                string subject = "Welcome to Embedly!";
                string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.SignUpTemplate}");
                string emailBody = signUpTemplate.Replace("{AccountName}", account.BusinessName);
                bool sendEmail = await _messenger.SendEmail(account.EmailAddress, _appSettings.SourceEmailAddress, emailBody, subject);

                if (!sendEmail)
                {
                    Log.Error($"Method RegisterAsync: Unable to send sign up email to user {account.BusinessName}");
                }
                Log.Information($"Method RegisterAsync: Successfully send sign up email to user {account.BusinessName}");

                return response;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<bool>> ForgotPasswordAsync(ForgotPasswordModel model, DateTime currentDateTime)
        {
            var response = new ServiceResponse<bool>();

            if (model is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);

                return response;
            }

            if (string.IsNullOrEmpty(model.Email))
            {
                response.AddError(ErrorConstants.ErrorMessage005);

                return response;
            }

            var validateSettings = _notificationService.ValidateSettings(_appSettings);
            if (validateSettings.Any())
            {
                foreach (var item in validateSettings)
                {
                    response.AddError(item);
                    return response;
                }
            }

            var user = await _userManager.FindByEmailAsync(model.Email.ToLower());
            if (user == null)
            {
                response.AddError(ErrorConstants.ErrorMessage003);

                return response;
            }

            var getBusinessName = await _unitOfWork.AccountRepository.Get(x => x.EmailAddress == model.Email.ToLower());
            if (getBusinessName is null)
            {
                var getBranch = await _unitOfWork.BranchesRepository.Get(x => x.Email == user.Email);
                getBusinessName = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == getBranch.AccountUserId);
            }

            ForgotPasswordEntryDto request = new()
            {
                BusinessName = getBusinessName.BusinessName,
                Email = model.Email
            };

            await _notificationService.SendForgotPasswordEmailsAsync(request);

            response.Data = true;
            return response;
        }

        public async Task<ServiceResponse<VerificationResponseDto>> ResetPasswordAsync(ResetPasswordModel model, DateTime currentDateTime)
        {
            var response = new ServiceResponse<VerificationResponseDto>();

            if (model is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);
                return response;
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                response.AddError("password not matched");
                return response;
            }

            if (string.IsNullOrEmpty(model.Email))
            {
                response.AddError("Enter a valid email linked to your account");
                return response;
            }

            AccountUser? userModel = await _userManager.Users.Where(x => x.EmailAddress == model.Email.ToLower()).FirstOrDefaultAsync();

            if (userModel is null)
            {
                response.AddError(ErrorConstants.ErrorMessage008);
                return response;
            }

            userModel.PasswordHash = _userManager.PasswordHasher.HashPassword(userModel, model.NewPassword);

            userModel.Password = HashHelper.ComputeSha256Hash(model.NewPassword);
            userModel.DateLastUpdated = DateTime.UtcNow;
            userModel.LockoutEnabled = false;
            userModel.AccessFailedCount = 0;

            if (userModel.IsFirstTimeLogin == true)
            {
                userModel.IsFirstTimeLogin = false;
            }

            var update = await _userManager.UpdateAsync(userModel);
            if (update.Succeeded)
            {
                var success = new VerificationResponseDto()
                {
                    Status = "success",
                    StatusMessage = "password was reset successfully"
                };
                response.Data = success;
            }
            else
            {
                foreach (var item in update.Errors)
                {
                    Log.Error(ErrorConstants.ErrorMessage002 + ", Error: " + item.Description);
                    response.AddError("Unable to reset password, try again later");
                }
            }
            return response;
        }

        public async Task<ServiceResponse<VerificationResponseDto>> VerifyResetPasswordAsync(ResetPasswordModel model, DateTime currentDateTime)
        {
            var response = new ServiceResponse<VerificationResponseDto>();

            if (model is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);

                return response;
            }

            var queryForgotPassordEntries = await _unitOfWork.ForgotPasswordRepository.GetAll();
            var requestToken = await queryForgotPassordEntries.Where(x => x.Email != null && x.Email.ToLower() == model.Email.ToLower()).FirstOrDefaultAsync();

            if (requestToken == null)
            {
                response.AddError(ErrorConstants.ErrorMessage015);
                return response;
            }

            if (string.IsNullOrEmpty(model.Email))
            {
                response.AddError(ErrorConstants.ErrorMessage005);
                return response;
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                response.AddError(ErrorConstants.ErrorMessage008);
                return response;
            }

            VerificationResponseDto data;

            if (requestToken != null && requestToken.IsReset)
            {
                data = new VerificationResponseDto()
                {
                    Status = PasswordResetStatuses.PASSWORD_HAS_BEEN_RESET_ALREADY,
                    StatusMessage = ErrorConstants.ErrorMessage014
                };
                response.Data = data;
                return response;
            }

            if (requestToken != null && requestToken.DateSent.HasValue)
            {
                if (currentDateTime > requestToken.DateSent.Value.AddMinutes(_appSettings.PasswordResetLinkExpirationTimeInMinutes))
                {
                    data = new VerificationResponseDto()
                    {
                        Status = PasswordResetStatuses.PASSWORD_RESET_LINK_HAS_EXPIRED,
                        StatusMessage = ErrorConstants.ErrorMessage013
                    };
                    response.Data = data;
                    return response;
                }
            }

            data = new VerificationResponseDto()
            {
                Status = PasswordResetStatuses.PASSWORD_RESET_VERIFIED,
                StatusMessage = string.Empty
            };
            response.Data = data;
            return response;
        }

        public async Task<ServiceResponse<bool>> DeleteAsync(Guid id, DateTime currentDateTime)
        {
            var response = new ServiceResponse<bool>();

            var userId = id.ToString();
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                response.AddError(AccountErrorConstants.ErrorMessage021);
                response.Data = false;
                return response;
            }

            var deleteEntry = await _userManager.DeleteAsync(user);
            if (!deleteEntry.Succeeded)
            {
                response.Data = false;
                if (deleteEntry == null || deleteEntry.Errors == null || deleteEntry.Errors.Any() == null)
                {
                    response.Data = false;
                }

                response.AddError(deleteEntry.Errors.FirstOrDefault().Description);
            }

            if (response.HasError)
            {
                return response;
            }

            response.Data = true;
            return response;
        }

        public async Task<ServiceResponse<bool>> ResendVerificationCodeAsync(string email, DateTime currentDateTime)
        {
            var response = new ServiceResponse<bool>();

            var validateSettings = _notificationService.ValidateSettings(_appSettings);
            if (validateSettings.Any())
            {
                foreach (var item in validateSettings)
                {
                    response.AddError(item);
                    return response;
                }
            }

            if (string.IsNullOrEmpty(email))
            {
                Log.Error(AccountErrorConstants.ErrorMessage021);
                response.AddError(ErrorConstants.ErrorMessage023);
            }

            if (response.HasError)
            {
                return response;
            }

            var user = await _userManager.Users.Where(x => x.Email == email.ToLower()).FirstOrDefaultAsync();
            if (user == null)
            {
                response.AddError(AccountErrorConstants.ErrorMessage022);
                response.Data = false;
                return response;
            }

            var userItem = _mapper.Map<NewUserDto>(user);
            var notify = await _notificationService.SendActivationOtpAsync(userItem, currentDateTime);

            if (notify.HasError)
            {
                foreach (var item in notify.ErrorMessages)
                {
                    response.AddError(item);
                    return response;
                }
            }

            response.Data = true;
            response.Message = "Verification code sent!";
            return response;
        }

        public async Task<ServiceResponse<bool>> ConfirmPassword(ConfrimPasswordModel model)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                Log.Information($"Method: ConfirmPassword {JsonConvert.SerializeObject(model)}");
                if (model is null)
                {
                    response.AddError(ErrorConstants.ErrorMessage001);

                    return response;
                }

                if (string.IsNullOrEmpty(model.Email))
                {
                    response.AddError(ErrorConstants.ErrorMessage005);

                    return response;
                }

                var user = await _userManager.FindByEmailAsync(model.Email.ToLower());
                if (user == null)
                {
                    response.AddError(ErrorConstants.ErrorMessage003);

                    return response;
                }

                var hashedPassword = HashHelper.ComputeSha256Hash(model.Password);

                if (user.Password == hashedPassword)
                {
                    response.Data = true;
                    response.Message = "success";
                    return response;
                }
                response.Data = false;
                response.Message = "password not matched";

                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> UploadAvatar(string avartarUrl, Guid accountUserId, string username)
        {
            var response = new ServiceResponse<string>();

            var getuser = await _unitOfWork.AccountUserRepository.Get(x => x.Id == accountUserId);

            if (getuser is null)
            {
                response.Message = "user not found";
                response.AddError(response.Message);
                return response;
            }

            getuser.Avatar = avartarUrl;
            getuser.DateLastUpdated = DateTime.UtcNow;

            await _unitOfWork.AccountUserRepository.Upsert(getuser);
            await _unitOfWork.CompletedAsync(username);

            response.Message = "success";
            response.Data = "Account updated successfully";

            return response;
        }

        public async Task<ServiceResponse<bool>> ResetPasswordVerificationAsync(VerifyResetPasswordOTP validateOtp, DateTime currentDateTime)
        {
            var response = new ServiceResponse<bool>();

            if (validateOtp is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.Email))
            {
                response.AddError("Enter a valid email linked to your account");
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.Otp))
            {
                response.AddError("Enter the otp sent to your email or phone");
                return response;
            }

            ValidateOtpRequest validate = new()
            {
                Email = validateOtp.Email,
                OTP = validateOtp.Otp
            };

            var validateToken = await AccountPhoneEmailVerificationAsync(validate);
            if (validateToken.Data)
            {
                var userModel = await _userManager.Users.Where(x => x.EmailAddress == validateOtp.Email.ToLower()).FirstOrDefaultAsync();
                if (userModel == null)
                {
                    response.AddError(ErrorConstants.ErrorMessage008);
                    response.Data = false;
                    return response;
                }
                response.Data = true;

                return response;
            }
            Log.Error(ErrorConstants.ErrorMessage002);
            response.AddError("Unable to validate otp, try again later");
            return response;
        }

        public async Task<ServiceResponse<string>> LogoutAsync(string email)
        {
            ServiceResponse<string> response = new();
            try
            {
                var getSession = await _context.UserValidations.Where(c => c.EmailAddress.ToLower() == email.ToLower()).FirstOrDefaultAsync();

                getSession.IsSessionActive = false;

                var resp = _context.SaveChanges();

                if (resp < 1)
                {
                    Log.Error($"Method LogoutAsync: unable to log user out {email}");
                    response.Message = "Logout unsuccessful";
                    response.Data = response.Message;
                    return response;
                }

                Log.Information($"Method LogoutAsync: success");
                response.Data = "Logout successful";
                response.Message = "success";
                return response;
            }
            catch (Exception ex)
            {
                response.Data = ex.Message;
                response.AddError(ex.Message);
                return response;
            }
        }

        //public async Task<ServiceResponse<string>> ValidateAccount(string accountNumber)
        //{
        //    ServiceResponse<string> response = new();

        //    try
        //    {
        //        ValidateAccountResquest request = new()
        //        {
        //            nuban = accountNumber
        //        };

        //        var isAccountAvailable = await _unitOfWork.AccountRepository.Get(x => x.SterlingAccountNumber == accountNumber);

        //        if (isAccountAvailable is not null)
        //        {
        //            response.Message = "Account number is already used";
        //            response.AddError(response.Message);
        //            return response;
        //        }

        //        var accountDetails = await _virtualAccountService.GetAccountDetails(request);

        //        if (!accountDetails.Data.isSuccess)
        //        {
        //            Log.Error($"Method ValidateAccount: unable to validate account number {accountNumber}");
        //            Log.Information($"Method ValidateAccount: {accountDetails.Data.content.responseText}");
        //            response.Message = accountDetails.Data.content.responseText;
        //            response.Data = response.Message;
        //            response.AddError(response.Message);
        //            return response;
        //        }

        //        int rndNumber = Util.GenerateSecureRandomNumber(100000, 999999);

        //        string messageBody = $"Your One Time Password(OTP) for your Embedly sign-up is {rndNumber} Expires in 5mins. If you did not initiate this request kindly send an email to embedly@sterling.ng.\n Do not share your OTP with anyone.";

        //        string subject = "Account number validation";

        //        if (accountDetails.Data.content.records.email is not null || !string.IsNullOrEmpty(accountDetails.Data.content.records.email))
        //        {
        //            _ = IsValidNewToken(accountDetails.Data.content.records.email);

        //            var emailToken = new EmailToken
        //            {
        //                Token = rndNumber.ToString(),
        //                Email = accountDetails.Data.content.records.email,
        //                ExpireDate = DateTime.UtcNow.AddMinutes(5)
        //            };
        //            _context.EmailTokens.Add(emailToken);
        //            await _context.SaveChangesAsync();

        //            await _messenger.SendEmail(accountDetails.Data.content.records.email, _appSettings.SourceEmailAddress, messageBody, subject);
        //            await _messenger.SendSms(messageBody, accountDetails.Data.content.records.moB_NUM);

        //            response.Data = accountDetails.Data.content.responseText;
        //            response.Message = "Account validated successfully, check your phone number or email for OTP";
        //            return response;
        //        }
        //        else
        //        {
        //            await _messenger.SendSms(messageBody, accountDetails.Data.content.records.moB_NUM);
        //            response.Data = accountDetails.Data.content.responseText;
        //            response.Message = "Account validated successfully, check your phone number or email for OTP";
        //            return response;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Data = ex.Message;
        //        response.AddError(ex.Message);
        //        return response;
        //    }
        //}

        public async Task<ServiceResponse<string>> ValidateAccount(string accountNumber)
        {
            ServiceResponse<string> response = new();

            try
            {
                ValidateAccountResquest request = new()
                {
                    nuban = accountNumber
                };

                var isAccountAvailable = await _unitOfWork.AccountRepository.Get(x => x.SterlingAccountNumber == accountNumber);

                if (isAccountAvailable is not null)
                {
                    response.Message = "Account number is already used";
                    response.AddError(response.Message);
                    return response;
                }

                var accountDetails = await _virtualAccountService.GetFullAccountDetails(request);

                if (accountDetails.Data.BankAccountFullInfo.CUR_CODE != "NGN")
                {
                    response.Message = $"Only Naira account can be used";
                    Log.Information($"Method ValidateAccount: {response.Message}");
                    response.Data = response.Message;
                    response.AddError(response.Message);
                    return response;
                }

                if (accountDetails.Data.BankAccountFullInfo.NUBAN == null)
                {
                    response.Message = $"unable to validate account number {accountNumber}";
                    Log.Information($"Method ValidateAccount: {response.Message}");
                    response.Data = response.Message;
                    response.AddError(response.Message);
                    return response;
                }

                int rndNumber = Util.GenerateSecureRandomNumber(100000, 999999);

                string messageBody = $"Your One Time Password(OTP) for your Embedly sign-up is {rndNumber} Expires in 5mins. If you did not initiate this request kindly send an email to embedly@sterling.ng.\n Do not share your OTP with anyone.";

                string subject = "Account number validation";

                if (accountDetails.Data.BankAccountFullInfo.email is not null || !string.IsNullOrEmpty(accountDetails.Data.BankAccountFullInfo.email))
                {
                    await IsValidNewToken(accountDetails.Data.BankAccountFullInfo.email);

                    var emailToken = new EmailToken
                    {
                        Token = rndNumber.ToString(),
                        Email = accountDetails.Data.BankAccountFullInfo.email,
                        ExpireDate = DateTime.UtcNow.AddMinutes(5)
                    };
                    _context.EmailTokens.Add(emailToken);
                    await _context.SaveChangesAsync();

                    await _messenger.SendEmail(accountDetails.Data.BankAccountFullInfo.email, _appSettings.SourceEmailAddress, messageBody, subject);
                    await _messenger.SendSms(messageBody, accountDetails.Data.BankAccountFullInfo.TEL_NUM);

                    response.Message = "Account validated successfully, check your phone number or email for OTP";
                    response.Data = response.Message;
                    return response;
                }
                else
                {
                    await _messenger.SendSms(messageBody, accountDetails.Data.BankAccountFullInfo.TEL_NUM);
                    response.Message = "Account validated successfully, check your phone number or email for OTP";
                    response.Data = response.Message;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Data = ex.Message;
                response.AddError(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<bool>> AccountSignUpVerificationAsync(SignUpOtpRequest validateOtp)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                DateTime today = DateTime.UtcNow;
                var getExist = await _context.EmailTokens.FirstOrDefaultAsync(b => b.Token == validateOtp.OTP && b.ExpireDate > today);

                if (getExist != null)
                {
                    response.Data = true;
                    _context.Remove(getExist);
                    await _context.SaveChangeAsync("Token validation");
                    response.Message = "success";
                    return response;
                }
                response.Data = false;
                response.Message = "unable to validate token";
                return response;
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.AddError(ex.Message);
                return response;
            }
        }

        public async Task IsValidNewToken(string email)
        {
            var existingToken = await _context.EmailTokens
                .Where(et => et.Email == email && et.ExpireDate > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (existingToken is not null)
            {
                _context.Remove(existingToken);
                _context.SaveChanges();
            }
        }

        public async Task<ServiceResponse<string>> ValidateUserSession(string email)
        {
            var response = new ServiceResponse<string>();

            if (string.IsNullOrEmpty(email))
            {
                response.AddError(ErrorConstants.ErrorMessage005);

                return response;
            }

            var validateSettings = _notificationService.ValidateSettings(_appSettings);
            if (validateSettings.Any())
            {
                foreach (var item in validateSettings)
                {
                    response.AddError(item);
                    return response;
                }
            }

            var user = await _context.UserValidations.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == email.ToLower());
            if (user == null)
            {
                response.AddError(ErrorConstants.ErrorMessage005);

                return response;
            }

            if (user.IsSessionActive)
            {
                ForgotPasswordEntryDto request = new()
                {
                    BusinessName = "",
                    Email = email
                };

                await _notificationService.SendSessionValidationOTO(request.Email);

                response.Message = "OTP sent successfully";
                response.Data = response.Message;
                return response;
            }

            response.Message = "user does not have a valid user session";

            response.Data = response.Message;
            return response;
        }

        public async Task<ServiceResponse<bool>> SessionDeactivationVerificationAsync(VerifySessionOTP validateOtp)
        {
            var response = new ServiceResponse<bool>();

            if (validateOtp is null)
            {
                response.AddError(ErrorConstants.ErrorMessage001);
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.Email))
            {
                response.AddError("Enter a valid email linked to your account");
                return response;
            }

            if (string.IsNullOrEmpty(validateOtp.Otp))
            {
                response.AddError("Enter the otp sent to your email");
                return response;
            }

            ValidateOtpRequest validate = new()
            {
                Email = validateOtp.Email,
                OTP = validateOtp.Otp
            };

            var validateToken = await AccountPhoneEmailVerificationAsync(validate);
            if (validateToken.Data)
            {
                var userModel = await _context.UserValidations.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == validateOtp.Email.ToLower());
                if (userModel != null)
                {
                    userModel.IsSessionActive = false;

                    _context.UserValidations.Update(userModel);
                    await _context.SaveChangesAsync();

                    response.AddError(ErrorConstants.ErrorMessage008);
                    response.Data = false;
                    return response;
                }
                response.Data = true;

                return response;
            }
            Log.Error(ErrorConstants.ErrorMessage002);
            response.AddError("Unable to validate otp, try again later");
            return response;
        }
    }
}