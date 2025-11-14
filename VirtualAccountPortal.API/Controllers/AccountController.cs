using Microsoft.AspNetCore.Cors;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Constants;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors]
    public class AccountController : RootController
    {
        private readonly IUserService _userService;

        private readonly IDecryptEncryptService _encryptedService;
        private readonly IAccountService _accountService;

        public AccountController(IUserService userService, IDecryptEncryptService decryptEncryptService, IAccountService accountService)
        {
            _userService = userService;
            _encryptedService = decryptEncryptService;
            _accountService = accountService;
        }

        private string ValidateSignUp(RegisterUserDto registerUser)
        {
            if (Regex.IsMatch(registerUser.PhoneNumber, @"((^+)(234){1}[0–9]{10})|((^234)[0–9]{10})|((^0)(7|8|9){1}(0|1){1}[0–9]{8})")) return "invalid phone number";
            if (string.IsNullOrEmpty(registerUser.Email) || string.IsNullOrWhiteSpace(registerUser.Email)) return "email can not be null";
            if (string.IsNullOrEmpty(registerUser.BusinessName) || string.IsNullOrWhiteSpace(registerUser.BusinessName)) return "Business name can not be null";
            if (string.IsNullOrEmpty(registerUser.BusinessCategory) || string.IsNullOrWhiteSpace(registerUser.BusinessCategory)) return "Business category can not be null";
            return null;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] string param)
        {
            var result = new ServiceResponse<AuthenticateUserDto>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                if (param == null || string.IsNullOrEmpty(param))
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<RegisterUserDto>(param);
                var val = ValidateSignUp(decryptObj);
                if (val is not null)
                {
                    result.Message = val;
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(result);
                }
                if (decryptObj.IsIntegratedPartner && (string.IsNullOrEmpty(decryptObj.NameEnquiryUrl) || string.IsNullOrEmpty(decryptObj.ApiKey) || string.IsNullOrEmpty(decryptObj.FundsTransferUrl)))
                {
                    result.Message = "one of the request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(result);
                }

                string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*\W).{8,}$";
                string password = decryptObj.Password;
                bool isMatch = Regex.IsMatch(password, passwordPattern);

                if (!isMatch)
                {
                    result.Message = ErrorConstants.ErrorMessage009;
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(result);
                }

                result = await _userService.RegisterAsync(decryptObj, CurrentDateTime);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("account-validation")]
        public async Task<IActionResult> AccountValidation([FromBody] string param)
        {
            var result = new ServiceResponse<BaseApiResponse>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<ValidateOtpRequest>(param);

                result = await _userService.AccountVerificationAsync(decryptObj, CurrentDateTime);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("signin")]
        public async Task<ActionResult<ServiceResponse<AuthenticateUserDto>>> SignInAsync([FromBody] string param)
        {
            var result = new ServiceResponse<AuthenticateUserDto>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<AuthenticateCredentialsDto>(param);

                result = await _userService.AuthenticateAsync(decryptObj, CurrentDateTime);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] string param)
        {
            var result = new ServiceResponse<bool>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<ForgotPasswordModel>(param);

                result = await _userService.ForgotPasswordAsync(decryptObj, CurrentDateTime);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] string param)
        {
            var result = new ServiceResponse<VerificationResponseDto>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<ResetPasswordModel>(param);
                result = await _userService.ResetPasswordAsync(decryptObj, CurrentDateTime);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("reset-password-verification")]
        public async Task<IActionResult> ResetPasswordVerificationAsync(string param)
        {
            var result = new ServiceResponse<bool>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<VerifyResetPasswordOTP>(param);

                result = await _userService.ResetPasswordVerificationAsync(decryptObj, DateTime.UtcNow);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("resend-activation-code")]
        public async Task<IActionResult> ResendActivationCode([FromBody] string param)
        {
            var result = new ServiceResponse<bool>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<TokenDto>(param);

                result = await _userService.ResendVerificationCodeAsync(decryptObj.Email, CurrentDateTime);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpGet("get-account")]
        public async Task<IActionResult> GetAccount()
        {
            var result = new ServiceResponse<AccountUser>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                result = await _accountService.GetAccountById(UserID);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpPost("customer-refresh-token")]
        public async Task<IActionResult> RefreshCustomerTokenAync([FromBody] string param)
        {
            var result = new ServiceResponse<TokenRefreshResponse>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<TokenModel>(param);
                result = await _accountService.RefreshCustomerTokenAync(AUTHUsername, decryptObj);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpPost("confirm-password")]
        public async Task<IActionResult> ConfirmPassword([FromBody] string param)
        {
            var result = new ServiceResponse<bool>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }
                var decryptObj = _encryptedService.DecryptPayloadToModel<ConfrimPasswordModel>(param);
                result = await _userService.ConfirmPassword(decryptObj);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("update-avatar")]
        public async Task<IActionResult> UploadAvatar([FromBody] string param)
        {
            var result = new ServiceResponse<string>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.Decrypt(param);
                result = await _userService.UploadAvatar(decryptObj, UserID, AUTHUsername);

                //var guid = Guid.Parse("609c4985-c593-4718-9922-bb47ea8e35d6");
                //result = await _userService.UploadAvatar(decryptObj, guid, "tobechukwuonuigbo@gmail.com");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            var result = new ServiceResponse<string>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                result = await _userService.LogoutAsync(AUTHUsername);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        /// <summary>
        /// validate sterling account number
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("validate-account-number/{param}")]
        public async Task<IActionResult> ValidateAccount([FromRoute] string param)
        {
            var result = new ServiceResponse<string>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.Decrypt(param);

                string accountNumber = JsonConvert.DeserializeObject<string>(decryptObj);

                result = await _userService.ValidateAccount(accountNumber);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        /// <summary>
        /// validate account sign up
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost("account-sign-up-otp-validation")]
        public async Task<IActionResult> AccountSignUpVerificationAsync([FromBody] string param)
        {
            var result = new ServiceResponse<bool>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<SignUpOtpRequest>(param);
                result = await _userService.AccountSignUpVerificationAsync(decryptObj);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        /// <summary>
        /// deactivate user session
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost("deactivate-user-session/{param}")]
        public async Task<IActionResult> SessionDeactivation([FromRoute] string param)
        {
            var result = new ServiceResponse<string>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.Decrypt(param);

                string accountNumber = JsonConvert.DeserializeObject<string>(decryptObj);

                result = await _userService.ValidateUserSession(accountNumber);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        /// <summary>
        /// verify session deactivation OTP
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        [Route("session-deactivation-verification")]
        public async Task<IActionResult> SessionDeactivationVerificationAsync(string param)
        {
            var result = new ServiceResponse<bool>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _encryptedService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _encryptedService.DecryptPayloadToModel<VerifySessionOTP>(param);

                result = await _userService.SessionDeactivationVerificationAsync(decryptObj);

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _encryptedService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse<string[]>(result.ErrorMessages.ToArray()));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _encryptedService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }
    }
}