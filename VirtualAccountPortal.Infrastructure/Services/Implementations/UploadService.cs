using DocumentFormat.OpenXml.Office2010.Excel;
using Serilog;
using System.ComponentModel;
using VirtualAccountPortal.Core.Dtos.Account;
using VirtualAccountPortal.Core.Dtos.Upload;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Services.BlobStorage;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class UploadService : IUploadService
    {
        private readonly IAzureStorage _azureStrorage;
        private readonly IUnitOfWork _unitOfWork;

        public UploadService(IAzureStorage azureStorage, IUnitOfWork unitOfWork)
        {
            _azureStrorage = azureStorage;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResponse<List<string>>> UploadFiles(List<IFormFile> uploadFilesDto, string username, Guid id)
        {
            var result = new List<string>();

            var response = new ServiceResponse<List<string>>();
            try
            {
                var getUser = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == id);
                if (getUser == null) throw new CustomException("user not found");

                if (getUser.OnboardingStatus == OnboardingStatus.Awaiting_Verification.ToString())
                {
                    response.Message = "your profile is already awaiting verification";
                    response.Data = result;
                    return response;
                }

                foreach (var item in uploadFilesDto)
                {
                    var res = await _azureStrorage.UploadAsync(item, id);

                    string upload = string.Join(",", res.Blob.Uri);
                    result.Add(upload);
                }

                getUser.OnboardingStatus = OnboardingStatus.Awaiting_Verification.ToString();
                getUser.UploadedFiles = true;
                getUser.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.AccountRepository.Upsert(getUser);
                await _unitOfWork.CompletedAsync(username);

                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<string>> UpdateProfile(object uploadFilesDto, string username, Guid id)
        {
            var result = new List<UploadFile>();

            var response = new ServiceResponse<string>();
            try
            {
                var getUser = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == id);
                if (getUser == null) throw new CustomException("user not found");

                if (getUser.OnboardingStatus == OnboardingStatus.Awaiting_Verification.ToString())
                {
                    response.Message = "your profile is already aaiting verification";
                    return response;
                }

                var json = JsonConvert.SerializeObject(uploadFilesDto);
                var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);

                foreach (var item in dictionary)
                {
                    var add = new UploadFile
                    {
                        FileName = item.Key,
                        FileUrl = item.Value,
                        AccountUserId = id
                    };

                    result.Add(add);
                }

                await _unitOfWork.UploadFileRepository.AddRange(result);
                await _unitOfWork.CompletedAsync(username);

                getUser.OnboardingStatus = OnboardingStatus.Awaiting_Verification.ToString();
                getUser.UploadedFiles = true;
                getUser.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.AccountRepository.Upsert(getUser);
                await _unitOfWork.CompletedAsync(username);

                response.Data = "profile updated successfully";
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        public async Task<ServiceResponse<List<GetUploadedFiles>>> GetUploadedFiles(Guid accountUserId)
        {
            List<GetUploadedFiles> results = new();

            var response = new ServiceResponse<List<GetUploadedFiles>>();
            try
            {
                var getFiles = await _unitOfWork.UploadFileRepository.GetAll(x => x.AccountUserId == accountUserId);

                if (getFiles == null) throw new CustomException("user not found");
                foreach (var item in getFiles)
                {
                    GetUploadedFiles result = new()
                    {
                        FileName = item.FileName,
                        FileUrl = item.FileUrl,
                    };
                    results.Add(result);
                }

                response.Data = results;
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                return response;
            }
        }

        public async Task<ServiceResponse<string>> UploadSingleFile(IFormFile file, Guid accountUserId)
        {
            var response = new ServiceResponse<string>();

            try
            {
                var getUser = await _unitOfWork.AccountRepository.Get(x => x.AccountUsers.Id == accountUserId) ?? throw new CustomException("user not found");
                if (getUser.OnboardingStatus == OnboardingStatus.Awaiting_Verification.ToString())
                {
                    response.Message = "your profile is already awaiting verification";
                    response.Data = response.Message;
                    return response;
                }

                Log.Information($"Method UploadSingleFile: about to upload a file for {accountUserId}");
                var upload = await _azureStrorage.UploadAsync(file, accountUserId);

                if (upload.Error)
                {
                    response.Data = upload.Status;
                    Log.Error($"Method UploadSingleFile: unable to upload a file for {accountUserId}");
                    return response;
                }
                response.Data = upload.Blob.Uri;
                response.Message = "file uploaded successfully";
                Log.Information($"Method UploadSingleFile: file uploaded successfully for {accountUserId}");

                getUser.OnboardingStatus = OnboardingStatus.Completed.ToString();
                getUser.UploadedFiles = true;
                getUser.ModifiedDate = DateTime.UtcNow;

                await _unitOfWork.AccountRepository.Upsert(getUser);

                var uploadedFile = new UploadFile
                {
                    AccountUserId = accountUserId,
                    AddedDate = DateTime.UtcNow,
                    FileName = file.FileName,
                    FileUrl = response.Data,
                    Id = Guid.NewGuid(),
                };

                await _unitOfWork.UploadFileRepository.Add(uploadedFile);
                await _unitOfWork.CompletedAsync(getUser.EmailAddress);

                return response;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }
    }
}