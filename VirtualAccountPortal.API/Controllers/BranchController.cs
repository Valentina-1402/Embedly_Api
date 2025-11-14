using Microsoft.AspNetCore.Cors;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using VirtualAccountPortal.Core.Dtos.Branches;

namespace VirtualAccountPortal.API.Controllers
{
    [EnableCors]
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : RootController
    {
        private readonly IBranchService _branchServiceService;
        private readonly IDecryptEncryptService _decryptEncryptService;

        public BranchController(IBranchService branchServiceService, IDecryptEncryptService decryptEncryptService)
        {
            _branchServiceService = branchServiceService;
            _decryptEncryptService = decryptEncryptService;
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("create-branch")]
        public async Task<IActionResult> CreateBranch([FromBody] string param)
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<CreateBranchDto>(param);
                if (!ModelState.IsValid)
                {
                    result.Message = "One of the properties is null or empty";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }
                result = await _branchServiceService.CreateBranch(decryptObj, AUTHUsername);
                var val = ValidateBranchSignUp(decryptObj);
                if (val is not null)
                {
                    result.Message = val;
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(result);
                }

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

        private string ValidateBranchSignUp(CreateBranchDto registerUser)
        {
            if (Regex.IsMatch(registerUser.PhoneNumber, @"((^+)(234){1}[0–9]{10})|((^234)[0–9]{10})|((^0)(7|8|9){1}(0|1){1}[0–9]{8})")) return "invalid phone number";
            if (string.IsNullOrEmpty(registerUser.Email) || string.IsNullOrWhiteSpace(registerUser.Email)) return "email can not be null";
            return null;
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpGet("get-branches-by-accountuserid")]
        public async Task<IActionResult> GetBranchByAccountUserId()
        {
            var result = new ServiceResponse<List<GetBranchDto>>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                result = await _branchServiceService.GetBranchByAccountUserId(UserID);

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

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpGet("get-branch-by-id")]
        public async Task<IActionResult> GetBranchById(string param)
        {
            var result = new ServiceResponse<List<GetBranchDto>>();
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<Guid>(param);

                await _branchServiceService.GetBranchById(decryptObj);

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

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("update-branch-role")]
        public async Task<IActionResult> UpdateBranchRole([FromBody] string param)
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<UpdateBranchRole>(param);
                if (!ModelState.IsValid)
                {
                    result.Message = "Ond of the parameter is null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                result = await _branchServiceService.UpdateBranchRole(decryptObj, AUTHUsername);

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

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("delete-branch-role")]
        public async Task<IActionResult> DeleteBranchRole([FromBody] string param)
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<UpdateBranchRole>(param);
                if (!ModelState.IsValid)
                {
                    result.Message = "Ond of the parameter is null";
                    Log.Information(result.Message);
                    jsonString = JsonConvert.SerializeObject(result);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                result = await _branchServiceService.DeleteBranchRole(decryptObj, AUTHUsername);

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
    }
}