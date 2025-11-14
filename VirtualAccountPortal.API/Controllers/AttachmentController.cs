using Newtonsoft.Json;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.Admin;
using VirtualAccountPortal.Core.Dtos.Upload;
using VirtualAccountPortal.Shared.Pagination;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentController : RootController
    {
        private readonly IUploadService _uploadService;
        private readonly IDecryptEncryptService _decryptEncryptService;

        public AttachmentController(IUploadService upload, IDecryptEncryptService decryptEncryptService)
        {
            _uploadService = upload;
            _decryptEncryptService = decryptEncryptService;
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("update-profile")]
        public async Task<IActionResult> Upload([FromBody] string param)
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

                var decryptObj = _decryptEncryptService.DecryptPayloadToModel<object>(param);

                result = await _uploadService.UpdateProfile(decryptObj, AUTHUsername, UserID);

                //var guid = Guid.Parse("668930e6-1e97-4158-8f6d-2dae753a419c");
                //result = await _uploadService.UpdateProfile(decryptObj, "abujainvestments@gmail.com", guid);
                if (!result.HasError)
                {
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return Ok(result.Data);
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

        [Authorize("ShouldBeInitiatorOrApprover")]
        [HttpGet("get-uploaded-files")]
        public async Task<IActionResult> GetUploadedFiles([FromQuery] string param)
        {
            var result = new ServiceResponse<List<GetUploadedFiles>>();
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

                result = await _uploadService.GetUploadedFiles(serialise);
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

        private static bool ValidateFile(IFormFile file)
        {
            bool result = false;

            // Get the file extension
            var ext = Path.GetExtension(file.FileName).ToLower();

            // Check if the file extension is among the allowed types
            if (ext == ".pdf" || ext == ".png" || ext == ".jpeg" || ext == ".jpg" || ext == ".webp")
            {
                result = true;
            }
            else
            {
                result = false;
            }

            return result;
        }

        [Authorize("ShouldBeCooperateAdmin")]
        [HttpPost("upload-single-file")]
        public async Task<IActionResult> UploadSingleFile([FromForm] IFormFile file)
        {
            var result = new ServiceResponse<string>();
            string jsonString = string.Empty;
            string encrypRes = string.Empty;

            try
            {
                bool validate = ValidateFile(file);

                if (!validate)
                {
                    result.Message = "File not supported";
                    Log.Error(result.Message);
                    result.Data = result.Message;
                    jsonString = JsonConvert.SerializeObject(ApiResponse(result.Data, result.Message));
                    encrypRes = _decryptEncryptService.Encrypt(jsonString);
                    return StatusCode(400, result.Message);
                }

                result = await _uploadService.UploadSingleFile(file, UserID);
                if (!result.HasError)
                {
                    return Ok(result.Data);
                }

                return StatusCode(500, result.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);
                return StatusCode(500, result.Message);
            }
        }
    }
}