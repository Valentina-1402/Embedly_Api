using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Shared.Pagination;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : RootController
    {
        private readonly IAccountGeneratedService _accountGeneratedService;
        private readonly IDecryptEncryptService _encryptedService;
        private readonly IVirtualAccountService _virtualAccountService;

        public TransactionController(IAccountGeneratedService accountGeneratedService, IDecryptEncryptService encryptedService, IVirtualAccountService virtualAccountService)
        {
            _accountGeneratedService = accountGeneratedService;
            _encryptedService = encryptedService;
            _virtualAccountService = virtualAccountService;
        }

        [Authorize("ShouldBeCooperateAdminOrViewer")]
        [HttpGet("get-transactions-by-account-number")]
        public async Task<IActionResult> GetTransactionByAccountNumber([FromQuery] string param)
        {
            var result = new ServiceResponse<GetTransactionByAccountNumberResponse>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<GetTransactionByAccountNumber>(param);

                result = await _accountGeneratedService.GetTransactionByAccountNumber(decryptObj);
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
        [HttpGet("get-transactions-by-date")]
        public async Task<IActionResult> GetTransactionsByDate([FromQuery] string param)
        {
            var result = new ServiceResponse<GetTransactionsByDate>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<GetTransactionsByDateRequest>(param);

                result = await _accountGeneratedService.GetTransactionsByDate(decryptObj);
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
        [HttpGet("get-transaction-by-id/{param}")]
        public async Task<IActionResult> GetTransactionById([FromRoute] string param)
        {
            var result = new ServiceResponse<GetTransactionById>();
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

                var serialise = JsonConvert.DeserializeObject<Guid>(decryptObj);

                result = await _virtualAccountService.GetTransactionById(serialise);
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
        [HttpGet("get-inflow-by-accountnumber")]
        public async Task<IActionResult> GetInflowByAccountNumber([FromQuery] string param)
        {
            var result = new ServiceResponse<GetAllInflows>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<GetInflowByAccountNumberRequest>(param);

                result = await _virtualAccountService.GetInflowByAccountNumber(decryptObj.AccountNumber);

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
    }
}