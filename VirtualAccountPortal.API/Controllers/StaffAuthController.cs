using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.Branches;
using VirtualAccountPortal.Core.Dtos.OneToken;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffAuthController : RootController
    {
        private readonly IStaffAuthService _staffAuthService;
        private readonly IDecryptEncryptService _decryptEncryptService;

        public StaffAuthController(IStaffAuthService staffAuthService, IDecryptEncryptService decryptEncryptService)
        {
            _staffAuthService = staffAuthService;
            _decryptEncryptService = decryptEncryptService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] string param)
        {
            var result = new ServiceResponse<AdminUserSignInResponse>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                if (param == null)
                {
                    result.Message = "Request body can not be null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<StaffLoginDto>(param);
                result = await _staffAuthService.UserSignInAsync(ClientIp, IssuedTokenDate, decryptObj);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [AllowAnonymous]
        [HttpPost("one-token-login")]
        public async Task<ActionResult> OneTokenLogin([FromBody] StaffLoginDto model)
        {
            var result = await _staffAuthService.OneTokenLogin(model);

            if (result.IsSuccessful)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("authenticate-signin")]
        public async Task<IActionResult> AuthenticateSignIn([FromBody] string param)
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
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<OneTokenRequest>(param);
                if (!ModelState.IsValid) return BadRequest();
                Log.Information($"Method - AuthenticateSignIn: about to authenticate user sign in. Request:{decryptObj}");

                if (!ModelState.IsValid) throw new Exception();
                result = await _staffAuthService.AuthenticateSigninAsync(decryptObj);
                Log.Information($"Method - AuthenticateSignIn: successfully authenticate user sign in. Response:{result}");
                if (!result.HasError && result.Data)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdminOrInitiatorOrApprover")]
        [HttpGet("get-current-signedin-user")]
        public async Task<IActionResult> GetCurrentSignedInUser()
        {
            var result = new ServiceResponse<AdminUser>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                Log.Information($"Method - GetCurrentSignedInUser: about to get the current signed in user. Request:{UserID}");
                result = await _staffAuthService.GetCurrentSignedInUserAsync(UserID);
                Log.Information($"Method - GetCurrentSignedInUser: successfully get the current signed in user. Response:{result}");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdmin")]
        [HttpPost("create-admin-user")]
        public async Task<IActionResult> CreateAdmin([FromBody] string param)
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
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<CreateAdminDto>(param);

                Log.Information($"Method - CreateAdmin: about to add new admin user. Request:{UserID}");
                result = await _staffAuthService.CreateAdmin(decryptObj, AdminAUTHUsername);
                Log.Information($"Method - CreateAdmin: successfully add new admin user. Response:{result}");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdmin")]
        [HttpPost("edit-admin-role")]
        public async Task<IActionResult> EditAdminRole([FromBody] string param)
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
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<EditAdminDto>(param);

                Log.Information($"Method - EditAdminRole: about to edit admin role. Request:{decryptObj.AdminUserId}");
                result = await _staffAuthService.EditAdminRole(decryptObj, AdminAUTHUsername);

                Log.Information($"Method - EditAdminRole: successfully edit amin role. Response:{result}");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdmin")]
        [HttpPost("delete-admin")]
        public async Task<IActionResult> DeleteAdmin([FromBody] string param)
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
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.Decrypt(param);

                var serialise = JsonConvert.DeserializeObject<Guid>(decryptObj);

                Log.Information($"Method - DeleteAdmin: about to delete an admin. Request:{serialise}");
                result = await _staffAuthService.DeleteAdmin(serialise, AdminAUTHUsername);

                Log.Information($"Method - DeleteAdmin: successfully delete an admin. Response:{result}");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-all-admin")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var result = new ServiceResponse<List<GetAllAdminDto>>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                Log.Information($"Method - GetAllAdmin: about to get all all admin");
                result = await _staffAuthService.GetAllAdmins();
                Log.Information($"Method - GetAllAdmin: successfully get all admin. Response:{result}");

                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewerOrAdminOrInitiatorOrApprover")]
        [HttpPost("admin-refresh-token")]
        public async Task<IActionResult> AdminRefreshTokenAync([FromBody] string param)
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
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<TokenModel>(param);
                result = await _staffAuthService.RefreshAdminTokenAync(AdminAUTHUsername, decryptObj);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeAdminOrInitiatorOrApprover")]
        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            var result = new ServiceResponse<string>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                result = await _staffAuthService.LogoutAsync(AdminAUTHUsername);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        //[HttpGet("get-AD-detail-by-email")]
        //public async Task<IActionResult> GetADDetailByEmail([FromQuery] string email)
        //{
        //    var result = await _staffAuthService.GetADDetailByEmail(email);
        //    return Ok(result);
        //}
    }
}