using Microsoft.AspNetCore.Http;

namespace VirtualAccountPortal.Core.Dtos.Upload
{
    public class UploadFilesDto
    {
        public List<IFormFile> Files { get; set; }
    }
}