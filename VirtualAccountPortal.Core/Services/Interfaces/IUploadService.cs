using Microsoft.AspNetCore.Http;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.Upload;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IUploadService
    {
        Task<ServiceResponse<List<string>>> UploadFiles(List<IFormFile> uploadFilesDto, string username, Guid id);

        Task<ServiceResponse<List<GetUploadedFiles>>> GetUploadedFiles(Guid accountUserId);

        Task<ServiceResponse<string>> UploadSingleFile(IFormFile file, Guid accountUserId);

        Task<ServiceResponse<string>> UpdateProfile(object uploadFilesDto, string username, Guid id);
    }
}