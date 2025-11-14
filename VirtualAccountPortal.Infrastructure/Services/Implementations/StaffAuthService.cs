using Serilog;
using System.Net;
using System.ServiceModel;
using System.Xml.Linq;
using VirtualAccountPortal.Core.Constants;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Services.ArrayOfXElementService;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class StaffAuthService : IStaffAuthService
    {
        private readonly AppSettings _appSettings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IJwtService _jwtService;
        private readonly INotificationService _notificationService;
        private readonly AppDbContext _context;
        private readonly IMessenger _messenger;

        public StaffAuthService(IOptions<AppSettings> options, IUnitOfWork unitOfWork, IMapper mapper, IJwtService jwtService, INotificationService notificationService, AppDbContext context, IMessenger messenger)
        {
            _appSettings = options.Value;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _jwtService = jwtService;
            _notificationService = notificationService;
            _context = context;
            _messenger = messenger;
        }

        public async Task<ServiceResponse<AdminUserSignInResponse>> UserSignInAsync(string clientIp, DateTime? tokenIssuedDate, StaffLoginDto userSignInRequest)
        {
            if (_appSettings == null || _appSettings.JwtSettings == null)
            {
                throw new NotImplementedException("Application settings not found");
            }
            else if (string.IsNullOrEmpty(_appSettings.EwService) || string.IsNullOrEmpty(_appSettings.LdapService))
            {
                throw new NotImplementedException("Api settings not found");
            }

            userSignInRequest.Username = userSignInRequest.Username.ToLower();

            var jwtSettings = _appSettings.JwtSettings;
            var signInResponse = new AdminUserSignInResponse();
            var responseData = new ServiceResponse<AdminUserSignInResponse>();
            var currentTime = DateTime.UtcNow;

            var userValidation = new UserValidation();
            var userValidationAsQueryable = _context.UserValidations.AsQueryable();

            var validateUser = await _unitOfWork.AdminUserRepository.Get(x => x.Username.ToLower() == userSignInRequest.Username);

            if (validateUser == null)
            {
                responseData.Data = null;
                responseData.Message = ErrorConstants.ErrorMessage024;
                responseData.AddError(responseData.Message);
                return responseData;
            }

            try
            {
                userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == validateUser.Email.ToLower());
                if (userValidation == null)
                {
                    var addUserValidation = new UserValidation
                    {
                        EmailAddress = validateUser.Email,
                        CreatedDate = DateTime.UtcNow,
                        ExpiresIn = DateTime.MinValue,
                    };
                    await _context.UserValidations.AddAsync(addUserValidation);
                    await _context.SaveChangesAsync();
                    userValidation = await userValidationAsQueryable.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == validateUser.Email.ToLower());
                }

                if (userValidation.IsSessionActive && userValidation.ExpiresIn < currentTime || !userValidation.IsSessionActive && userValidation.ExpiresIn > currentTime)
                {
                    userValidation = await _context.UserValidations.FirstOrDefaultAsync(x => x.EmailAddress.ToLower() == validateUser.Email.ToLower());
                    userValidation.IsSessionActive = false;
                    await _context.SaveChangesAsync();
                }
                else if (userValidation.IsSessionActive)
                {
                    signInResponse.UserName = userSignInRequest.Username;
                    signInResponse.ResponseCode = HttpStatusCode.Forbidden;
                    signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage032;
                    responseData.Data = signInResponse;
                    responseData.AddError(signInResponse.ResponseDescription);
                    return responseData;
                }

                using (LDAPService.ldapSoapClient client = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.LdapService)))
                {
                    Log.Information($"Method Admin UserSignInAsync: about to call LDAP Soap client service {userSignInRequest.Username}");
                    var loginResponse = await client.loginAsync(userSignInRequest.Username, userSignInRequest.Password);

                    if (!loginResponse)
                    {
                        await client.CloseAsync();
                        var loginCount = await UpdateLoginCount(userSignInRequest.Username, HttpStatusCode.NotFound);
                        if (loginCount.ResponseCode == HttpStatusCode.NotFound)
                        {
                            signInResponse.ResponseCode = HttpStatusCode.NotFound;
                            signInResponse.ResponseDescription = "Operation Unsuccessful. Incorrect user details";
                            responseData.Data = signInResponse;
                            responseData.AddError(signInResponse.ResponseDescription);
                            Log.Error($"Method Admin UserSignInAsync: {signInResponse.ResponseDescription}");
                            return responseData;
                        }

                        signInResponse.LoginCount = GetUserByUserNameAsync(userSignInRequest.Username).Result.LoginCount;

                        if (loginCount.IsLockedOut)
                        {
                            signInResponse.UserName = userSignInRequest.Username;
                            signInResponse.LoginCount = loginCount.LoginCount;
                            signInResponse.ResponseCode = HttpStatusCode.Forbidden;
                            signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage017;
                            responseData.Data = signInResponse;
                            responseData.AddError(signInResponse.ResponseDescription);
                            Log.Error($"Method Admin UserSignInAsync: {signInResponse.ResponseDescription}");
                            return responseData;
                        }

                        signInResponse.UserName = userSignInRequest.Username;
                        signInResponse.LoginCount = loginCount.LoginCount;
                        signInResponse.ResponseCode = HttpStatusCode.BadRequest;
                        int countOut = 4;
                        int result = (int)(countOut - signInResponse.LoginCount);
                        signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage002 + $"... You have {result} tries left!";
                        responseData.Data = signInResponse;
                        responseData.Message = signInResponse.ResponseDescription;
                        responseData.AddError(signInResponse.ResponseDescription);
                        Log.Error($"Method Admin UserSignInAsync: {signInResponse.ResponseDescription}");
                        return responseData;
                    }
                    Log.Information($"Method Admin UserSignInAsync: successfully called LDAP Soap client service");

                    await client.CloseAsync();

                    var user = new AdminUserDto();
                    var existingUser = await GetUserByUserNameAsync(userSignInRequest.Username);
                    if (existingUser.IsLogin == true)
                    {
                        responseData.AddError(AccountErrorConstants.ErrorMessage032);
                        signInResponse.ResponseCode = HttpStatusCode.Conflict;

                        responseData.Data = signInResponse;
                        return responseData;
                    }
                    var userClaimMapperModel = new AdminUser();

                    if (existingUser != null)
                    {
                        var loginCountStatus = GetUserByUserNameAsync(userSignInRequest.Username).Result.IsLockedOut;

                        if ((bool)loginCountStatus)
                        {
                            signInResponse.UserName = userSignInRequest.Username;
                            signInResponse.ResponseCode = HttpStatusCode.Forbidden;
                            signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage017;
                            responseData.Data = signInResponse;
                            return responseData;
                        }
                        await UpdateLoginCount(existingUser.Email, HttpStatusCode.OK);

                        var getSessionStatus = ValidateSession(tokenIssuedDate, existingUser.LastLoginActivity);
                        if (getSessionStatus == "Invalid Session")
                        {
                            ///Expire the existing refresh token found in the db and throw a custom exception
                            existingUser.RefreshTokenExpiryTime.AddMinutes(-jwtSettings.RefreshTokenExpiryInDays);
                            await _unitOfWork.AdminUserRepository.Upsert(existingUser);
                            await _unitOfWork.CompletedAsync(user.UserName);
                            throw new CustomException("Session Expired");
                        }

                        ///Sync with AD to ensure userprofile is update-to-date
                        LDAPService.ldapSoapClient ldapService = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.LdapService));
                        Log.Information($"Method Admin UserSignInAsync: About to call LDAP Service for get Info2");
                        var userFullInfo = await ldapService.GetInfo2Async(userSignInRequest.Username);//Calling Getinfo endpoint to get user information from active directory profile
                        Log.Information($"Method Admin UserSignInAsync: Successfuly called LDAP Service for get Info2");

                        var escapedChar = ArrayOfXElementToDataSet.EscapeXMLValue(userFullInfo);
                        var parsedData = XElement.Parse(escapedChar); //Using XMLParser to read data
                        parsedData.DescendantNodesAndSelf().ToArray();  // This gathers the CData response object to an array list
                        await ldapService.CloseAsync();

                        dynamic userRecord;

                        ///Add User to DB by calling GetADDetails on ewService
                        EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService));

                        Log.Information($"Method Admin UserSignInAsync: About to call EW Client Service for GetADDetailsAsync {userSignInRequest.Username}");

                        userRecord = await ewsClient.GetADDetailsAsync(userSignInRequest.Username);

                        Log.Information($"Method Admin UserSignInAsync: Successfully called EW Client Service for GetADDetailsAsync");

                        var xElementToDataSet = new ArrayOfXElementToDataSet();
                        var xmlToDataSet = xElementToDataSet.ToDataSet(userRecord);
                        var dataValues = xmlToDataSet.Tables.SyncRoot[0].Rows[0].ItemArray;

                        user.Firstname = dataValues[3].ToString();
                        user.Lastname = dataValues[4].ToString();
                        user.Email = dataValues[2].ToString();
                        user.UserName = dataValues[0].ToString();

                        xElementToDataSet = new ArrayOfXElementToDataSet();
                        dataValues = xmlToDataSet.Tables.SyncRoot[0].Rows[0].ItemArray;

                        AdminUserDto existingUserModel = new();

                        existingUserModel.Email = existingUser.Email;
                        existingUser.Firstname = user.Firstname;
                        existingUser.Lastname = user.Lastname;
                        existingUserModel.UserName = user.UserName;
                        existingUserModel.IsAppover = (bool)existingUser.IsApprover;
                        existingUserModel.IsInitiator = (bool)existingUser.IsInitiator;
                        existingUserModel.IsAdmin = (bool)existingUser.IsAdmin;
                        existingUserModel.IsActive = existingUser.IsActive;

                        existingUserModel.LastLoginActivity = DateTime.UtcNow;

                        var existingUserClaims = userClaimMapperModel.UserClaimMapper(existingUserModel);
                        existingUserClaims.ClientIp = clientIp;

                        ///Setup user claims for authentication and authorization
                        var existingUserClaimsIdentity = CreateClaims(existingUserClaims);

                        signInResponse.Id = existingUser.Id;
                        signInResponse.UserName = existingUserModel.UserName;
                        signInResponse.ResponseCode = HttpStatusCode.OK;
                        signInResponse.AccessToken = _jwtService.GenerateToken(existingUser.Id.ToString(), existingUserClaimsIdentity, existingUser.Email);
                        signInResponse.Email = existingUser.Email;
                        signInResponse.IsAdmin = existingUser.IsAdmin;
                        signInResponse.IsInitiator = existingUser.IsInitiator;
                        signInResponse.IsApprover = existingUser.IsApprover;
                        signInResponse.RefreshToken = _jwtService.GenerateRefreshToken();
                        signInResponse.LoginCount = existingUser.LoginCount;
                        signInResponse.Gender = dataValues[20].ToString();
                        signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage003;
                        //signInResponse.Location = await _userService.GetCurrentUserLocationAsync(existingUser.Id);

                        ///Add generated refresh token to db
                        existingUser.RefreshToken = signInResponse.RefreshToken;
                        existingUser.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(jwtSettings.RefreshTokenExpiryInDays);

                        AdminUserDto model = new();
                        model.Email = existingUserModel.Email.ToLower();
                        model.UserName = existingUserModel.UserName;
                        model.Firstname = existingUserModel.Firstname;
                        model.Lastname = existingUserModel.Lastname;
                        model.LastLoginActivity = existingUserModel.LastLoginActivity;
                        model.IsFirstTimeLogin = existingUser.IsFirstTimeLogin;
                        model.IsActive = true;
                        model.IsAppover = (bool)existingUser.IsApprover;
                        model.IsInitiator = (bool)existingUser.IsInitiator;
                        model.IsAdmin = (bool)existingUser.IsAdmin;
                        //model.IsLogin = (bool)existingUser.IsLogin;

                        var data = await UpdateUserAsync(model, model.Email);
                    }
                    else
                    {
                        signInResponse.ResponseCode = HttpStatusCode.Unauthorized;
                        signInResponse.ResponseDescription = AccountErrorConstants.ErrorMessage031;
                    }
                }
            }
            catch (Exception ex)
            {
                signInResponse.ResponseDescription = ex.Message;
                Log.Error(ex.Message);
                throw;
            }
            responseData.Data = signInResponse;
            return responseData;
        }

        public async Task<UserResponseModel> UpdateLoginCount(string username, HttpStatusCode responseCode)
        {
            UserResponseModel userCreated = new UserResponseModel();

            try
            {
                var foundUser = await _unitOfWork.AdminUserRepository.Get(x => x.Username == username && x.IsActive);

                if (foundUser != null)
                {
                    if (responseCode == HttpStatusCode.OK)
                    {
                        foundUser.LoginCount = 0;
                        foundUser.IsLockedOut = false;
                    }
                    else
                    {
                        foundUser.LoginCount += 1;
                        if (foundUser.LoginCount >= Convert.ToInt32(_appSettings.PasswordLockCount))
                        {
                            foundUser.IsLockedOut = true;
                        }
                    }

                    foundUser.ModifiedDate = DateTime.UtcNow;
                    await _unitOfWork.CompletedAsync(username);
                    userCreated.LoginCount = (int)foundUser.LoginCount;
                    userCreated.IsLockedOut = (bool)foundUser.IsLockedOut;
                }
                else
                {
                    userCreated.ResponseCode = HttpStatusCode.NotFound;
                    userCreated.ResponseDescription = "Operation Unsuccessful. Incorrect user details";
                }
            }
            catch (Exception ex)
            {
                userCreated.ResponseCode = HttpStatusCode.InternalServerError;
                userCreated.ResponseDescription = "Operation Unsuccessful";
            }

            return userCreated;
        }

        public async Task<AdminUser> GetUserByUserNameAsync(string userName)
        {
            Log.Information("Method: GetUserByUserName Implementation.  Fetching User by GetUserByUserName");
            var user = new AdminUser();
            var foundUser = await _unitOfWork.AdminUserRepository.Get(x => x.Username.ToLower() == userName.ToLower() || x.Email.ToLower() == userName.ToLower());
            if (foundUser != null)
            {
                user.Id = foundUser.Id;
                user.Username = foundUser.Username;
                user.Email = foundUser.Email;
                user.Firstname = foundUser.Firstname;
                user.Lastname = foundUser.Lastname;
                user.RefreshToken = foundUser.RefreshToken;
                user.RefreshTokenExpiryTime = foundUser.RefreshTokenExpiryTime;
                user.IsAdmin = foundUser.IsAdmin;
                user.IsInitiator = foundUser.IsInitiator;
                user.IsApprover = foundUser.IsApprover;
                user.IsActive = foundUser.IsActive;
                user.LoginCount = foundUser.LoginCount;
                user.IsLockedOut = foundUser.IsLockedOut;
                user.AddedDate = foundUser.AddedDate;
                user.ModifiedDate = foundUser.ModifiedDate;
                Log.Information($"Method: GetUserByUserName.  Operation successful");
            }
            else
            {
                Log.Information($"Method: GetUserByUserName.  Operation failed.  Response message: {UserErrorConstants.ErrorMessage003}");
                user = null;
            }
            return user;
        }

        public Dictionary<string, object> CreateClaims(UserClaims model)
        {
            Dictionary<string, object> claimsIdentity = new()
            {
                //{"AccountUserId", model.Id},
                {"UserName", model.Username },
                {"Email", model.Email.ToLower() },
                {"isInitiator", model.IsInitiator },
                {"isApprover", model.IsAppover },
                {"isAdmin", model.IsAdmin },
                {"isActive", model.IsActive },
                {"SessionActivated", model.LastLoginActivity }
                //new Claim("ClientIp", model.ClientIp.ToString()),
            };

            return claimsIdentity;
        }

        private string ValidateSession(DateTime? dateIssued, DateTime? lastLoginActivity)
        {
            if (dateIssued == null || lastLoginActivity == null)
                return default;

            ///Due to the token issued date being converted to string and parsed in order to be read here, we repeat the process on the lastloginactivity
            ///date gotten from the db to ensure similarities
            ///Hack might not be the best action to take, but it works
            var formatTime = lastLoginActivity.Value.ToString();
            var parseFormat = DateTime.Parse(formatTime);
            if (dateIssued.Value >= parseFormat)
            {
                return "Valid Session";
            }
            else
            {
                return "Invalid Session";
            }
        }

        public async Task<UserResponseModel> UpdateUserAsync(AdminUserDto userDto, string userName)
        {
            var userUpdated = new UserResponseModel();

            if (userDto == null)
            {
                userUpdated.ResponseCode = HttpStatusCode.BadRequest;
                userUpdated.ResponseDescription = UserErrorConstants.ErrorMessage001;
                return userUpdated;
            }

            if (userDto.Id == Guid.Empty)
            {
                userUpdated.ResponseCode = HttpStatusCode.NotFound;
                userUpdated.ResponseDescription = UserErrorConstants.ErrorMessage002;
                return userUpdated;
            }

            var user = _mapper.Map<AdminUserDto, AdminUser>(userDto);
            user.ModifiedDate = DateTime.UtcNow;
            await _unitOfWork.AdminUserRepository.Upsert(user);
            await _unitOfWork.CompletedAsync(userName);

            userUpdated = _mapper.Map<AdminUser, UserResponseModel>(user);
            userUpdated.ResponseCode = HttpStatusCode.OK;
            userUpdated.ResponseDescription = UserErrorConstants.ErrorMessage004;

            return userUpdated;
        }

        public async Task<AuthURLResponseModel> OneTokenLogin(StaffLoginDto request)
        {
            if (_appSettings == null || _appSettings.JwtSettings == null)
            {
                throw new NotImplementedException("Application settings not found");
            }
            else if (string.IsNullOrEmpty(_appSettings.EwService) || string.IsNullOrEmpty(_appSettings.LdapService))
            {
                throw new NotImplementedException("Api settings not found");
            }

            var signInResponse = new AuthURLResponseModel();

            try
            {
                using (LDAPService.ldapSoapClient client = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.LdapService)))
                {
                    var loginResponse = await client.loginAsync(request.Username, request.Password);
                    if (!loginResponse)
                    {
                        signInResponse.IsSuccessful = false;
                        signInResponse.EmailAddress = null;
                        signInResponse.PhoneNo = null;
                        await client.CloseAsync();

                        return signInResponse;
                    }
                    else if (loginResponse)
                    {
                        dynamic userRecord;

                        using (EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService)))
                        {
                            userRecord = await ewsClient.GetADDetailsAsync(request.Username);
                        }

                        LDAPService.ldapSoapClient ldapService = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.LdapService));

                        await ldapService.CloseAsync();

                        var xElementToDataSet = new ArrayOfXElementToDataSet();

                        var xmlToDataSet = xElementToDataSet.ToDataSet(userRecord);
                        var dataValues = xmlToDataSet.Tables.SyncRoot[0].Rows[0].ItemArray;

                        signInResponse.EmailAddress = dataValues[2];
                        signInResponse.PhoneNo = dataValues[18];
                        signInResponse.IsSuccessful = true;
                    }
                    return signInResponse;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                return signInResponse;
            }
        }

        //public async Task<ServiceResponse<bool>> AuthenticateSigninAsync(OtpModel otpCredentials)
        //{
        //    Log.Information("Authenticating Login");

        //    bool response;
        //    var result = new ServiceResponse<bool>();

        //    if (string.IsNullOrEmpty(otpCredentials.token))
        //    {
        //        response = false;
        //        result.Data = response;
        //        result.Message = "token is empty";
        //        result.AddError(result.Message);
        //        return result;
        //    }

        //    Log.Information($"validating User credentials for username: {otpCredentials.userName}");
        //    var otpValidation = await _notificationService.LoginViaToken(otpCredentials.userName, otpCredentials.token);
        //    if (otpValidation.ResponseCode == HttpStatusCode.OK)
        //    {
        //        response = true;
        //        Log.Information($"Method AuthenticateSigninAsync: validating User credentials for username: {otpCredentials.userName} was successful");
        //    }
        //    else
        //    {
        //        response = false;
        //        Log.Error($"Method AuthenticateSigninAsync: validating User credentials for username: {otpCredentials.userName} was not successful");
        //    }

        //    result.Data = response;
        //    result.Message = response ? $"validating User credentials for username: {otpCredentials.userName} was successful" : $"validating User credentials for username: {otpCredentials.userName} was not successful";
        //    return result;
        //}

        public async Task<ServiceResponse<bool>> AuthenticateSigninAsync(OneTokenRequest otpCredentials)
        {
            Log.Information("Authenticating Login");

            ServiceResponse<bool> response = new();

            if (string.IsNullOrEmpty(otpCredentials.Token))
            {
                response.Data = false;
                return response;
            }

            Log.Information("validating User credentials");
            var otpValidation = await _notificationService.VerifyToken(otpCredentials);
            if (otpValidation.IsSuccessful)
            {
                response.Data = true;
            }
            else
            {
                response.Data = false;
            }

            return response;
        }

        public async Task<ServiceResponse<AdminUser>> GetCurrentSignedInUserAsync(Guid id)
        {
            var response = new AdminUser();
            var result = new ServiceResponse<AdminUser>();

            if (id == Guid.Empty)
            {
                result.Message = "id is null";
                result.AddError(result.Message);
                return result;
            }

            var existingUser = await _unitOfWork.AdminUserRepository.GetById(id);
            if (existingUser != null)
            {
                response = existingUser;
                result.Data = response;
            }

            return result;
        }

        public async Task<ServiceResponse<string>> CreateAdmin(CreateAdminDto request, string username)
        {
            var result = new ServiceResponse<string>();
            try
            {
                Log.Information($"Method: CreateAdmin Payload {JsonConvert.SerializeObject(request)}");

                var getAdim = await _unitOfWork.AdminUserRepository.Get(x => x.Email.ToLower() == request.Email.ToLower());

                if (getAdim != null)
                {
                    result.Message = "Admin already exists";
                    result.AddError(result.Message);
                    return result;
                }

                var getAdminADDetailByEmail = await GetADDetailByEmail(request.Email.ToLower());

                if (getAdminADDetailByEmail is null)
                {
                    result.Message = "This is not a valid sterling email, Please provide a valid email.";
                    Log.Information(result.Message);
                    result.AddError(result.Message);
                    return result;
                }

                var createAdmin = new AdminUser
                {
                    Firstname = request.Firstname,
                    Lastname = request.Lastname,
                    Email = request.Email.ToLower(),
                    Username = getAdminADDetailByEmail.Username.ToLower(),
                };
                if (request.Role == "Aprrover")
                {
                    createAdmin.IsApprover = true;
                    createAdmin.IsActive = true;
                }
                else
                {
                    createAdmin.IsInitiator = true;
                    createAdmin.IsActive = true;
                }

                Log.Information($"About to add a new admin {JsonConvert.SerializeObject(createAdmin)}");
                await _unitOfWork.AdminUserRepository.Add(createAdmin);
                await _unitOfWork.CompletedAsync(username);

                EmailTemplates? getTemplate = _context.EmailTemplates.Where(x => x.Id == _appSettings.EmailTemplatesCode.AdminAddition).FirstOrDefault();
                if (getTemplate == null)
                {
                    result.Message = "email template not found";
                    Log.Error(result.Message);
                }

                string body = getTemplate.Body.Replace("{UserName}", createAdmin.Username).Replace("{Role}", request.Role).Replace("{ECollectAdminWebsite}", _appSettings.EmailTemplatesCode.ECollectAdminWebsite);
                await _messenger.SendEmail(createAdmin.Email, _appSettings.SourceEmailAddress, body, getTemplate.Subject);

                result.Data = "Admin added successfully";
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> EditAdminRole(EditAdminDto request, string username)
        {
            var result = new ServiceResponse<string>();
            try
            {
                Log.Information($"Method: EditAdminRole Payload {JsonConvert.SerializeObject(request)}");
                var getAdmin = await _unitOfWork.AdminUserRepository.Get(x => x.Id == request.AdminUserId && x.IsActive);

                if (getAdmin is null) { result.Message = "Admin not found"; result.AddError(result.Message); return result; }

                if (request.Role.ToLower() == "initiator")
                {
                    getAdmin.IsInitiator = true;
                    getAdmin.IsApprover = false;
                }
                if (request.Role.ToLower() == "approver")
                {
                    getAdmin.IsApprover = true;
                    getAdmin.IsInitiator = false;
                }
                getAdmin.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.AdminUserRepository.Upsert(getAdmin);
                await _unitOfWork.CompletedAsync(username);

                result.Data = "role edited successfully";
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> DeleteAdmin(Guid adminUserId, string username)
        {
            var result = new ServiceResponse<string>();
            try
            {
                Log.Information($"Method: DeleteAdmin Payload {JsonConvert.SerializeObject(adminUserId)}");
                var getAdmin = await _unitOfWork.AdminUserRepository.Get(x => x.Id == adminUserId && x.IsActive);

                if (getAdmin is null) { result.Message = "Admin not found"; result.AddError(result.Message); return result; }

                await _unitOfWork.AdminUserRepository.Remove(getAdmin.Id);
                await _unitOfWork.CompletedAsync(username);
                result.Data = "Admin deleted successfully";
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<List<GetAllAdminDto>>> GetAllAdmins()
        {
            var result = new ServiceResponse<List<GetAllAdminDto>>();
            try
            {
                var query = await _unitOfWork.AdminUserRepository.GetAll(x => x.IsInitiator == true || x.IsApprover == true);

                var getAdmins = query.Where(x => x.IsActive && !x.IsDeleted);

                var res = new List<GetAllAdminDto>();

                foreach (var item in getAdmins)
                {
                    var admin = new GetAllAdminDto
                    {
                        AdminUserId = item.Id,
                        StaffName = $"{item.Firstname} {item.Lastname}",
                        Role = item.IsApprover == true ? "Approver" : "Initiator",
                        Email = item.Email
                    };

                    res.Add(admin);
                }
                result.Data = res;
                return result;
            }
            catch (CustomException ex)
            {
                Log.Error($"{ex.Message}");
                throw;
            }
        }

        public async Task<ServiceResponse<TokenRefreshResponse>> RefreshAdminTokenAync(string username, TokenModel tokenModel)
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

            var principal = _jwtService.DecodeAdminToken(accessToken);
            if (principal == null)
            {
                response.RefreshToken = null;
                response.AccessToken = null;
                response.ResponseCode = HttpStatusCode.BadRequest;
                response.ResponseDescription = AccountErrorConstants.ErrorMessage007;

                result.Data = response;
                return result;
            }

            var user = await _unitOfWork.AdminUserRepository.GetById(principal.Id);

            if (user == null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
            {
                response.RefreshToken = null;
                response.AccessToken = null;
                response.ResponseCode = HttpStatusCode.BadRequest;
                response.ResponseDescription = AccountErrorConstants.ErrorMessage007;

                result.Data = response;
                return result;
            }

            var userClaimMapperModel = new AdminUser();
            var claimUser = _mapper.Map<AdminUser, AdminUserDto>(user);
            var claims = userClaimMapperModel.UserClaimMapper(claimUser);

            //Setup user claims for token refresh
            var claimsIdentity = CreateClaims(claims);
            var newAccessToken = _jwtService.GenerateToken(user.Id.ToString(), claimsIdentity, username);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;

            await _unitOfWork.AdminUserRepository.Upsert(user);
            await _unitOfWork.CompletedAsync(username);

            response.RefreshToken = newRefreshToken;
            response.AccessToken = newAccessToken;
            response.ResponseCode = HttpStatusCode.OK;
            response.ResponseDescription = AccountErrorConstants.ErrorMessage006;

            result.Data = response;

            return result;
        }

        public async Task<GetADByEmailReponse> GetADDetailByEmail(string email)
        {
            dynamic userRecord;

            //Add User to DB by calling GetADDetails on ewService
            using (EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService)))
            {
                userRecord = await ewsClient.GetADDetailsByEmailAsync(email.ToLower());
            }

            var xElementToDataSet = new ArrayOfXElementToDataSet();

            var xmlToDataSet = xElementToDataSet.ToDataSet(userRecord);
            var dataValues = xmlToDataSet.Tables.SyncRoot[0].Rows[0].ItemArray;

            var result = new GetADByEmailReponse
            {
                Email = email.ToLower(),
                Firstname = dataValues[3],
                Lastname = dataValues[4],
                Username = dataValues[0]
            };
            return result;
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
    }
}