using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Branches;
using VirtualAccountPortal.Core.Dtos.GenratedAccount;

namespace VirtualAccountPortal.API.Controllers
{
    [EnableCors]
    [Route("api/[controller]")]
    [ApiController]
    public class VirtualAccountController : RootController
    {
        private readonly IAccountGeneratedService _accountGeneratedService;
        private readonly IDecryptEncryptService _decryptEncryptService;

        public VirtualAccountController(IAccountGeneratedService accountGeneratedService, IDecryptEncryptService decryptEncryptService)
        {
            _accountGeneratedService = accountGeneratedService;
            _decryptEncryptService = decryptEncryptService;
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpPost("generate-single-account")]
        public async Task<IActionResult> GenerateVirtualAccount([FromBody] string param)
        {
            var response = new ServiceResponse<GenerateAccountResponse>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                if (param == null)
                {
                    response.Message = "Request body can not be null";
                    Log.Information(response.Message);
                    jsonString = JsonConvert.SerializeObject(response);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }
                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<GenerateAccountRequest>(param);
                if (!ModelState.IsValid)
                {
                    response.Message = "Ond of the parameter is null";
                    Log.Information(response.Message);
                    jsonString = JsonConvert.SerializeObject(response);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                //Guid guid = Guid.Parse("ec6d1c8f-589b-41f4-9769-11d91a0d567d");

                response = await _accountGeneratedService.GenerateVirtualAccount(decryptObj, UserID, AUTHUsername);
                //response = await _accountGeneratedService.GenerateVirtualAccount(decryptObj, guid, "chikamso.nwani@sterling.ng");
                if (!response.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpPost("generate-bulk-accounts")]
        public async Task<IActionResult> GenerateVirtualAccount([FromForm] IFormFile file)
        {
            var response = new ServiceResponse<string>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                if (file == null)
                {
                    response.Message = "Request body can not be null";
                    Log.Information(response.Message);
                    jsonString = JsonConvert.SerializeObject(response);
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);

                    return BadRequest(encrypRes);
                }

                //Guid guid = Guid.Parse("22553f9b-d5cb-4e31-bff2-c53f7799d32c");

                //response = await _accountGeneratedService.GenerateBulkAccount(file, guid, "tobechukwuonuigbo@gmail.com");
                response = await _accountGeneratedService.GenerateBulkAccount(file, UserID, AUTHUsername);
                if (!response.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpGet("get-all-generated-account-by-accountuserid")]
        public async Task<IActionResult> GetAllAccountGeneratedByAccountUserId()
        {
            var response = new ServiceResponse<List<GeneratedAccountResponse>>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                response = await _accountGeneratedService.GetAllAccountGeneratedByAccountUserId(UserID);
                if (!response.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(encrypRes);
                }

                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                jsonString = JsonConvert.SerializeObject(ApiResponse(response.Data, response.Message));
                encrypRes = _decryptEncryptService.Encrypt(jsonString);
                return StatusCode(500, encrypRes);
            }
        }
    }
}