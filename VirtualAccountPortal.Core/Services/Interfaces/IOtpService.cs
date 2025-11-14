using VirtualAccountPortal.Shared.Models;

namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IOtpService
    {
        Task<GenerateOtpResponse> GenerateOtp(GenerateOtpRequest request);

        Task<ValidateOtpResponse> ValidateOtp(ValidateOtpRequest request);
    }
}