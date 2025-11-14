using VirtualAccountPortal.Shared.Services.ApiCaller.Interface;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class OtpService : IOtpService
    {
        private readonly AppSettings _appSettings;
        private readonly IHttpClientWrapper _httpClientWrapper;

        public OtpService(IOptions<AppSettings> appSettings, IHttpClientWrapper httpClientWrapper)
        {
            _appSettings = appSettings.Value;
            _httpClientWrapper = httpClientWrapper;
        }

        public async Task<GenerateOtpResponse> GenerateOtp(GenerateOtpRequest request)
        {
            var response = new GenerateOtpResponse();

            response = await _httpClientWrapper.PostAsyncEncrypted<GenerateOtpResponse>(_appSettings.OtpSettings.OTPCentralService, "api/v2/users/GenerateOTP", request);
            if (response.ResponseCode == "1")
            {
                return response;
            }

            return response;
        }

        public async Task<ValidateOtpResponse> ValidateOtp(ValidateOtpRequest request)
        {
            var response = new ValidateOtpResponse();

            response = await _httpClientWrapper.PostAsyncEncrypted<ValidateOtpResponse>(_appSettings.OtpSettings.OTPCentralService, "api/v2/users/ValidateOTP", request);
            if (response.ResponseCode == "1")
            {
                return response;
            }

            return response;
        }

        #region Mtoken

        //public async Task<BaseApiResponse> LoginViaToken(string Username, string Token)
        //{
        //    var response = new BaseApiResponse();
        //    string[] responsetemp = null;
        //    try
        //    {
        //        Logger.Info("Validating Token");

        //        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
        //        ServicePointManager.ServerCertificateValidationCallback += delegate
        //        {
        //            return true;
        //        };
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
        //        bool IsHttps = _appSettings.otpSettings.OTPIsHttpsOtp;

        //        OTPCentralServiceSoapClient LetsValidateOTP = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.otpSettings.OTPCentralService));
        //        if (IsHttps)
        //        {
        //            LetsValidateOTP = new OTPCentralServiceSoapClient(new BasicHttpsBinding(), new EndpointAddress(_appSettings.otpSettings.OTPCentralService));
        //            //LetsValidateOTP.InnerChannel.OperationTimeout = new TimeSpan(0, 5, 0);
        //            LetsValidateOTP.ClientCredentials.ServiceCertificate.SslCertificateAuthentication = new X509ServiceCertificateAuthentication()
        //            {
        //                CertificateValidationMode = X509CertificateValidationMode.None,
        //                RevocationMode = X509RevocationMode.NoCheck
        //            };
        //        }
        //        if (_appSettings.otpSettings.EnableOtp)
        //        {
        //            var resp = await LetsValidateOTP.OtpValidationAsync(Token, Username, _appSettings.otpSettings.OTPHashKey);
        //            string respo = resp.Body.OtpValidationResult;
        //            Logger.Info($"LoginViaToken for Username {Username} returned {respo}");
        //            responsetemp = respo.Split('|');
        //            if (responsetemp[0] == "00")
        //            {
        //                response.ResponseDescription = "Success";
        //                Logger.Info($"Otp validation completed with {response.ResponseDescription} status");
        //                response.ResponseCode = HttpStatusCode.OK;
        //            }
        //            else
        //            {
        //                response.ResponseDescription = "Failed";
        //                Logger.Info($"Otp validation completed with {response.ResponseDescription} status");
        //                response.ResponseCode = HttpStatusCode.Unauthorized;
        //            }
        //        }
        //        else
        //        {
        //            response.ResponseDescription = "Success";
        //            Logger.Info($"Otp validation completed with {response.ResponseDescription} status");
        //            response.ResponseCode = HttpStatusCode.OK;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.Error("An exception occured", ex);
        //        response.ResponseDescription = ErrorConstants.ErrorMessage002;
        //        response.ResponseCode = HttpStatusCode.Unauthorized;
        //    }
        //    return await Task.FromResult(response);
        //}

        #endregion Mtoken
    }
}