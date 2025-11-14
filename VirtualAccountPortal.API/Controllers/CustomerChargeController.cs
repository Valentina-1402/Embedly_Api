using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.CustomerCharge;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerChargeController : RootController
    {
        private readonly ICustomerChargeService _customerChargeService;
        private readonly IDecryptEncryptService _decryptEncryptService;

        public CustomerChargeController(ICustomerChargeService customerChargeService, IDecryptEncryptService decryptEncryptService)
        {
            _customerChargeService = customerChargeService;
            _decryptEncryptService = decryptEncryptService;
        }

        [Authorize("ShouldBeAdmin")]
        [HttpPost("add-new-charge")]
        public async Task<IActionResult> AddNewCustomerChargeAsync([FromBody] AddNewCustomerCharge param)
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

                //var decryptObj = _decryptEncryptService.DecryptPayloadToModel<AddNewCustomerCharge>(param);

                result = await _customerChargeService.AddNewCustomerChargeAsync(param, AdminAUTHUsername);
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
        [HttpGet("get-all-charges")]
        public async Task<IActionResult> GetAllCustomerChargesAsync()
        {
            var result = new ServiceResponse<List<CustomerChargeDto>>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                result = await _customerChargeService.GetAllCustomerChargesAsync();
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return StatusCode(500, encrypRes);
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
        [HttpGet("get-charge-by-customer-id")]
        public async Task<IActionResult> GetCustomerChargeByIdAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<CustomerChargeDto>();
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
                result = await _customerChargeService.GetCustomerChargeByIdAsync(serialise);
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
        [HttpPut("update-customer-charge")]
        public async Task<IActionResult> UpdateCustomerServiceChargeAsync([FromBody] string param)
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<CustomerChargeDto>(param);

                result = await _customerChargeService.UpdateCustomerServiceChargeAsync(decryptObj, AdminAUTHUsername);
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
        [HttpPost("delete-charge-by-customer-id")]
        public async Task<IActionResult> DeleteCustomerServiceChargeAsync([FromQuery] string param)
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
                result = await _customerChargeService.DeleteCustomerServiceChargeAsync(serialise, AdminAUTHUsername);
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