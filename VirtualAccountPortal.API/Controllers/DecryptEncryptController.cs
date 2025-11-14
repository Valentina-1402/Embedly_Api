using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VirtualAccountPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DecryptEncryptController : ControllerBase
    {
        private readonly IDecryptEncryptService _decryptEncryptService;

        public DecryptEncryptController(IDecryptEncryptService decryptEncryptService)
        {
            _decryptEncryptService = decryptEncryptService;
        }

        [HttpPost("encrypt")]
        public async Task<IActionResult> Encrypt([FromBody]string param)
        {
            var result = _decryptEncryptService.Encrypt(param);
            return Ok(result);
        }

        [HttpPost("decrypt")]
        public async Task<IActionResult> Decrypt([FromBody]string param)
        {
            var result = _decryptEncryptService.Decrypt(param);
            return Ok(result);
        }
    }
}