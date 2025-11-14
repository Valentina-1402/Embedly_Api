using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.VAccount;
using VirtualAccountPortal.Shared.Pagination;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : RootController
    {
        private readonly IAdminService _adminService;
        private readonly IAccountService _accountService;
        private readonly IDecryptEncryptService _encryptedService;
        private readonly IAccountGeneratedService _accountGeneratedService;
        private readonly IVirtualAccountService _virtualAccountService;

        public AdminController(IAdminService adminService, IAccountService accountService, IDecryptEncryptService encrytedService, IAccountGeneratedService accountGeneratedService, IVirtualAccountService virtualAccountService)
        {
            _adminService = adminService;
            _accountService = accountService;
            _encryptedService = encrytedService;
            _accountGeneratedService = accountGeneratedService;
            _virtualAccountService = virtualAccountService;
        }

        [Authorize("ShouldBeInitiator")]
        [HttpGet("get-pending-request-initiator")]
        public async Task<IActionResult> GetPendingRequest([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetPendingRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);

                result = await _adminService.GetPendingRequestAsync(decryptObj);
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

        [Authorize("ShouldBeInitiator")]
        [HttpGet("get-approved-request-initiator")]
        public async Task<IActionResult> GetApprovedRequestAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetApprovedRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);

                result = await _adminService.GetApprovedRequestAsync(decryptObj, AdminAUTHUsername);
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

        [Authorize("ShouldBeInitiator")]
        [HttpGet("get-returned-request-initiator")]
        public async Task<IActionResult> GetReturnedRequestAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetReturnedRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);
                result = await _adminService.GetReturnedRequestAsync(decryptObj, AdminAUTHUsername);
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

        [Authorize("ShouldBeInitiator")]
        [HttpPost("approve-pending-request-initiator")]
        public async Task<IActionResult> ApprovedPendingRequestAccount([FromBody] string param)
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<ApprovePendingAccountRequestDto>(param);

                result = await _accountService.ApprovedPendingRequestAccountInitiator(decryptObj, AdminAUTHUsername, ClientIp);
                //result = await _accountService.ApprovedPendingRequestAccountInitiator(decryptObj, "Olalekanam", ClientIp);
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

        [Authorize("ShouldBeInitiator")]
        [HttpPost("reject-pending-request-initiator")]
        public async Task<IActionResult> DeclinePendingRequestAccount([FromBody] string param)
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<DeclinePendingAccountRequestDto>(param);

                result = await _accountService.DeclinePendingRequestAccount(decryptObj, AdminAUTHUsername, ClientIp);
                //result = await _accountService.DeclinePendingRequestAccount(decryptObj, "muyiwa.olalekan@sterling.ng");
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

        [Authorize("ShouldBeInitiatorOrApprover")]
        [HttpGet("get-pending-request-initiator-approver")]
        public async Task<IActionResult> GetPendingRequestApproverAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetPendingRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);
                result = await _adminService.GetPendingRequestApproverAsync(decryptObj);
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

        [Authorize("ShouldBeApprover")]
        [HttpGet("get-approved-request-approver")]
        public async Task<IActionResult> GetApprovedApproverRequestAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetApprovedApproverRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);

                result = await _adminService.GetApprovedApproverRequestAsync(decryptObj, AdminAUTHUsername);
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

        [Authorize("ShouldBeApprover")]
        [HttpGet("get-returned-request-approver")]
        public async Task<IActionResult> GetReturnedRequestApproverAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<GetReturnedRequestDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);

                result = await _adminService.GetReturnedRequestApproverAsync(decryptObj, AdminAUTHUsername);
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

        [Authorize("ShouldBeApprover")]
        [HttpPost("approve-pending-request-approver")]
        public async Task<IActionResult> ApprovedPendingRequestAccountAprrover([FromBody] string param)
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<ApprovePendingAccountRequestApprover>(param);

                result = await _accountService.ApprovedPendingRequestAccountAprrover(decryptObj, AdminAUTHUsername, ClientIp);
                //result = await _accountService.ApprovedPendingRequestAccountAprrover(decryptObj, "tobechukwu.onuigbo@sterling.ng", ClientIp);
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

        [Authorize("ShouldBeApprover")]
        [HttpPost("reject-pending-request-approver")]
        public async Task<IActionResult> DeclinePendingRequestAccountApprover([FromBody] string param)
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<DeclinePendingAccountRequestDto>(param);

                result = await _accountService.DeclinePendingRequestAccountApprover(decryptObj, AdminAUTHUsername, ClientIp);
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-all-partners")]
        public async Task<IActionResult> GetAllPartnerAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<AllPartnersDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<BaseQueryModel>(param);
                result = await _adminService.GetAllPartnerAsync(decryptObj);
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-partner-details")]
        public async Task<IActionResult> GetPartnerDetailsAsync([FromQuery] string param)
        {
            var result = new ServiceResponse<GetPartnerDetailsDto>();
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
                result = await _adminService.GetPartnerDetails(serialise);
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-audit-logs-for-initiator-approver")]
        public async Task<IActionResult> GetAuditLogForInitiatorAndApprover([FromQuery] string param)
        {
            var result = new ServiceResponse<PaginatedList<InitiatorApproverDto>>();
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

                var decryptObj = _encryptedService.DecryptPayloadToModel<QueryModel>(param);

                result = await _adminService.GetAuditLogForInitiatorAndApprover(decryptObj);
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-admin-summary")]
        public async Task<IActionResult> GetAdminSummary()
        {
            var result = new ServiceResponse<AdminDashboardResponse>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                result = await _adminService.GetAdminSummary();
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-accounts-generated-by-account-id")]
        public async Task<IActionResult> GetAccountGeneratedByAccountId([FromQuery] QueryModel model, [FromQuery] Guid accountId)
        {
            var result = new ServiceResponse<PaginatedList<GetAllAccountGeneratedResponse>>();

            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                //if (param == null)
                //{
                //    result.Message = "Request body can not be null";
                //    Log.Information(result.Message);
                //    jsonString = JsonConvert.SerializeObject(result);
                //    encrypRes = _encryptedService.Encrypt(jsonString);

                //    return BadRequest(encrypRes);
                //}

                //var decryptObj = _encryptedService.DecryptPayloadToModel<QueryModel>(param);

                result = await _adminService.GetAccountGeneratedByAccountId(model, accountId);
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

        [Authorize("ShouldBeAdmin")]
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-inflows-by-months")]
        public async Task<IActionResult> GetInflowByMonths()
        {
            var result = new ServiceResponse<GetInflowsByMonth>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;
            try
            {
                result = await _adminService.GetInflowByMonths();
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

        [Authorize("ShouldBeAdmin")]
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

        [Authorize("ShouldBeAdmin")]
        [HttpGet("get-admin-card-summary")]
        public async Task<IActionResult> AdminCardSummary([FromQuery] Query request)
        {
            var result = new ServiceResponse<List<GetTopCustomerDto>>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                result = await _adminService.AdminCardSummary(request);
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