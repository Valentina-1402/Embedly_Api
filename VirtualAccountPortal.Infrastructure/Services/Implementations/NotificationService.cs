using Microsoft.Extensions.Logging;
using OtpServices;
using RestSharp;
using Serilog;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Security;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Encryption;
using VirtualAccountPortal.Shared.Utils;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;
        private readonly AppSettings _appSettings;
        private readonly IMessenger _messenger;
        private readonly UserManager<AccountUser> _userManager;
        private readonly AppDbContext _context;

        public NotificationService(ILogger<NotificationService> logger, IOptions<AppSettings> appSettings, IMessenger messenger, UserManager<AccountUser> userManager, AppDbContext context)
        {
            _logger = logger;
            _appSettings = appSettings.Value;
            _messenger = messenger;
            _userManager = userManager;
            _context = context;
        }

        public async Task<ServiceResponse<bool>> SendActivationOtpAsync(NewUserDto user, DateTime currentDateTime)
        {
            var response = new ServiceResponse<bool>();
            Log.Information("Sending Welcome emails ... ");

            try
            {
                var validateSettings = ValidateSettings(_appSettings);
                if (validateSettings.Any())
                {
                    foreach (var item in validateSettings)
                    {
                        Log.Error(item);
                        response.AddError(item);
                        return response;
                    }
                }

                if (user == null)
                {
                    Log.Error("User data not found, try again later");
                    response.AddError(ErrorConstants.ErrorMessage001);
                    return response;
                }

                if (!string.IsNullOrEmpty(user.EmailAddress))
                {
                    await IsValidNewToken(user.EmailAddress);

                    int rndNumber = Util.GenerateSecureRandomNumber(100000, 999999);

                    var newPhoneToken = new EmailToken
                    {
                        Token = rndNumber.ToString(),
                        Email = user.EmailAddress,
                        ExpireDate = DateTime.UtcNow.AddMinutes(5)
                    };
                    _context.EmailTokens.Add(newPhoneToken);
                    var res = await _context.SaveChangesAsync();

                    if (res > 0)
                    {
                        string subject = "SignIn Request: One Time Password(OTP)";
                        string signInTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.SigninRequest}");
                        string emailBody = signInTemplate.Replace("{BusinessName}", user.BusinessName).Replace("{OTP}", rndNumber.ToString());
                        Log.Information($"Method SendActivationOtpAsync: about to send email {user.EmailAddress}");
                        var sendmail = await _messenger.SendEmail(user.EmailAddress, _appSettings.SourceEmailAddress, emailBody, subject);

                        if (sendmail)
                        {
                            Log.Information($"Method SendActivationOtpAsync: email was sent successfully");
                        }
                        Log.Information($"Method SendActivationOtpAsync: email was not sent successfully");
                    }
                }

                var userModel = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == user.PhoneNumber);

                if (userModel!.Email != null)
                {
                    userModel.IsEmailSent = true;
                    userModel.DateSent = currentDateTime;
                    userModel.DateLastUpdated = currentDateTime;
                }

                await _userManager.UpdateAsync(userModel);

                Log.Information("Account verification email has been sent to {user.Email} successfully at {time}", DateTime.Now);

                response.Data = true;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
            }

            return response;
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

        public async Task<ServiceResponse<bool>> SendForgotPasswordEmailsAsync(ForgotPasswordEntryDto forgotPasswordEntry)
        {
            var response = new ServiceResponse<bool>();
            _logger.LogInformation("Sending forgot password email ... ");

            var validateSettings = ValidateSettings(_appSettings);
            if (validateSettings.Any())
            {
                foreach (var item in validateSettings)
                {
                    response.AddError(item);
                    return response;
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(forgotPasswordEntry.Email))
                {
                    int rndNumber = Util.GenerateSecureRandomNumber(1000, 9999);

                    var newPhoneToken = new EmailToken
                    {
                        Token = rndNumber.ToString(),
                        Email = forgotPasswordEntry.Email,
                        ExpireDate = DateTime.UtcNow.AddMinutes(5)
                    };
                    _context.EmailTokens.Add(newPhoneToken);
                    var res = await _context.SaveChangesAsync();

                    string subject = "Reset Password";
                    string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.ResetPassword}");

                    if (res > 0)
                    {
                        string body = signUpTemplate.Replace("{BusinessName}", forgotPasswordEntry.BusinessName).Replace("{OTP}", rndNumber.ToString());

                        await _messenger.SendEmail(forgotPasswordEntry.Email, _appSettings.SourceEmailAddress, body, subject);
                    }
                }
                _logger.LogInformation("Password reset OTP has been sent to {entry.Email} successfully at {time}", DateTime.UtcNow);

                response.Data = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
            }

            return response;
        }

        public async Task<ServiceResponse<bool>> SendSessionValidationOTO(string email)
        {
            var response = new ServiceResponse<bool>();
            _logger.LogInformation("Sending session validation email ... ");

            var validateSettings = ValidateSettings(_appSettings);
            if (validateSettings.Any())
            {
                foreach (var item in validateSettings)
                {
                    response.AddError(item);
                    return response;
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(email))
                {
                    int rndNumber = Util.GenerateSecureRandomNumber(1000, 9999);

                    var newPhoneToken = new EmailToken
                    {
                        Token = rndNumber.ToString(),
                        Email = email,
                        ExpireDate = DateTime.UtcNow.AddMinutes(5)
                    };
                    _context.EmailTokens.Add(newPhoneToken);
                    var res = await _context.SaveChangesAsync();

                    string subject = "Session Deactivation";
                    string signUpTemplate = File.ReadAllText($"{AppDomain.CurrentDomain.BaseDirectory}{_appSettings.EmailTemplatesCode.SessionDeactivation}");

                    if (res > 0)
                    {
                        string body = signUpTemplate.Replace("{OTP}", rndNumber.ToString());

                        await _messenger.SendEmail(email, _appSettings.SourceEmailAddress, body, subject);
                    }
                }
                _logger.LogInformation("Session Validation OTP has been sent to {entry.Email} successfully at {time}", DateTime.UtcNow);

                response.Data = true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, ex);
            }

            return response;
        }

        public string[] ValidateSettings(AppSettings appSettings)
        {
            var response = new List<string>();

            if (string.IsNullOrEmpty(appSettings.SourceEmailAddress))
            {
                Log.Error(ErrorConstants.ErrorMessage003);

                response.Add("Unable to send message, try again later");
            }

            if (string.IsNullOrEmpty(_appSettings.BaseUrl))
            {
                Log.Error(ErrorConstants.ErrorMessage004);

                response.Add("Unable to send message, try again later");
            }

            if (string.IsNullOrEmpty(_appSettings.OtpSettings.OTPCentralService))
            {
                Log.Error(ErrorConstants.ErrorMessage021);

                response.Add("Unable to send message, try again later");
            }

            if (string.IsNullOrEmpty(_appSettings.OtpSettings.OTPClientId))
            {
                Log.Error(ErrorConstants.ErrorMessage022);

                response.Add("Unable to send message, try again later");
            }

            return response.ToArray();
        }

        public async Task<BaseApiResponse> LoginViaToken(string Username, string Token)
        {
            var response = new BaseApiResponse();
            string[] responsetemp = null;
            try
            {
                Log.Information("Method LoginViaToken: Validating Token");

                string otpService = _appSettings.OtpSettings.OTPCentralService;

                bool isHttps = _appSettings.OtpSettings.OTPIsHttpsOtp;

                string hasKey = _appSettings.OtpSettings.OTPHashKey;

                bool enableOtp = _appSettings.OtpSettings.EnableOtp;

                if (otpService == null)
                {
                    Log.Error($"Method LoginViaToken: value for otpService : {otpService} is null");
                }

                if (isHttps == null)
                {
                    Log.Error($"Method LoginViaToken: value for isHttps : {isHttps} is null");
                }

                if (hasKey == null)
                {
                    Log.Error($"Method LoginViaToken: value for hasKey : {hasKey} is null");
                }

                ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                ServicePointManager.ServerCertificateValidationCallback += delegate
                {
                    return true;
                };
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;

                OTPCentralServiceSoapClient LetsValidateOTP = new(new BasicHttpBinding(), new EndpointAddress(otpService));
                if (isHttps)
                {
                    LetsValidateOTP = new OTPCentralServiceSoapClient(new BasicHttpsBinding(), new EndpointAddress(_appSettings.OtpSettings.OTPCentralService));
                    //LetsValidateOTP.InnerChannel.OperationTimeout = new TimeSpan(0, 5, 0);
                    LetsValidateOTP.ClientCredentials.ServiceCertificate.SslCertificateAuthentication = new X509ServiceCertificateAuthentication()
                    {
                        CertificateValidationMode = X509CertificateValidationMode.None,
                        RevocationMode = X509RevocationMode.NoCheck
                    };
                }
                if (enableOtp == null)
                {
                    Log.Error($"Method LoginViaToken: value for enableOtp : {enableOtp} is null");
                }
                Log.Information($"Method LoginViaToken: about to call otiValidationAsync if enable is not null");
                if (enableOtp)
                {
                    Log.Information($"Method LoginViaToken: about to otpValidationAsync endpoint request {Token} {Username} {hasKey}");

                    if (enableOtp)
                    {
                        Log.Information($"Method LoginViaToken: request {Token} {Username} {hasKey}");

                        var resp = await LetsValidateOTP.OtpValidationAsync(Token, Username, hasKey);

                        Log.Information($"Method LoginViaToken: response from otp validation service {JsonConvert.SerializeObject(resp)}");

                        string respo = resp.Body.OtpValidationResult;
                        Log.Information("LoginViaToken for Username {Username} returned {@Response}", WebUtility.UrlEncode(Username), respo);
                        responsetemp = respo.Split('|');
                        if (responsetemp[0] == "00")
                        {
                            response.ResponseDescription = "Success";
                            Log.Information($"Otp validation completed with {response.ResponseDescription} status");
                            response.ResponseCode = HttpStatusCode.OK;
                        }
                        else
                        {
                            response.ResponseDescription = "Failed";
                            Log.Information($"Otp validation completed with {response.ResponseDescription} status");
                            response.ResponseCode = HttpStatusCode.Unauthorized;
                        }
                    }
                    else
                    {
                        response.ResponseDescription = "Success";
                        Log.Information($"Otp validation completed with {response.ResponseDescription} status");
                        response.ResponseCode = HttpStatusCode.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("An exception occured", ex.Message);
                response.ResponseDescription = ErrorConstants.ErrorMessage002;
                response.ResponseCode = HttpStatusCode.Unauthorized;
            }
            return await Task.FromResult(response);
        }

        public async Task<OneTokenResponse> VerifyToken(OneTokenRequest model)
        {
            var response = new OneTokenResponse();
            try
            {
                var secretkey = _appSettings.AESsecretkey;
                var vector = _appSettings.AESIv;
                var stringfyPayload = JsonConvert.SerializeObject(model);
                var encryptPayload = await DecryptEncrypt.Encrypt(stringfyPayload, secretkey, vector);
                var url = _appSettings.VerifyTokenURL;
                var payload = new OneTokenData
                {
                    Data = encryptPayload
                };
                Log.Information($"Verify One Token URL: {url}");

                var client = new RestClient(url);
                RestRequest request = new RestRequest(url, Method.Post);
                request.AddHeader("XApiKey", _appSettings.OneTokenXApiKey);
                request.AddJsonBody(payload);
                RestResponse apiResponse = await client.ExecuteAsync(request);
                Log.Information($"Make API call with status code: '{apiResponse.StatusCode}'");
                if (apiResponse.StatusCode == HttpStatusCode.OK)
                {
                    var deserializedResponse = JsonConvert.DeserializeObject<OneTokenData>(apiResponse.Content!);
                    var decryptResponse = await DecryptEncrypt.Decrypt(deserializedResponse!.Data!, secretkey, vector);
                    response = JsonConvert.DeserializeObject<OneTokenResponse>(decryptResponse);
                }
                else
                {
                    var deserializedResponse = JsonConvert.DeserializeObject<OneTokenData>(apiResponse.Content!);
                    var decryptResponse = await DecryptEncrypt.Decrypt(deserializedResponse!.Data!, secretkey, vector);
                    response = JsonConvert.DeserializeObject<OneTokenResponse>(decryptResponse);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"An error occured while verifying one token: {ex.Message}");
            }
            return response;
        }
    }
}