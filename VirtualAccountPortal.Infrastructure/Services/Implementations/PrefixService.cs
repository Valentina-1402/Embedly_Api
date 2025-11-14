using Serilog;
using VirtualAccountPortal.Core.Models;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Utils;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class PrefixService : IPrefixService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PrefixService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResponse<string>> CreatePrefix(Guid accountUserId, string username)
        {
            try
            {
                var response = new ServiceResponse<string>();
                var generate = await GenerateRandomThreeDigitNumber();

                Prefix newPrefix = new()
                {
                    AccountUserId = accountUserId,
                    PrefixNumber = generate
                };

                await _unitOfWork.PrefixRepository.Add(newPrefix);
                await _unitOfWork.CompletedAsync(username);

                response.Data = generate;
                response.Message = "success";
                return response;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }

        private async Task<string> GenerateRandomThreeDigitNumber()
        {
            
            string number;
            do
            {
                number = Util.GenerateSecureRandomNumber(0, 1000).ToString("D3");
            } while (await IsNumberGenerated(number));
            return number;
        }

        private async Task<bool> IsNumberGenerated(string number)
        {
            try
            {
                var getAllPrefix = await _unitOfWork.PrefixRepository.GetAll(x => x.PrefixNumber == number);

                if (getAllPrefix.Count == 0)
                {
                    return false;
                }
                return true;
            }
            catch (CustomException ex)
            {
                Log.Error(ex.Message);
                throw;
            }
        }
    }
}