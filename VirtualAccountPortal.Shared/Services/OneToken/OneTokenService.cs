using System.Net.Http.Json;

namespace VirtualAccountPortal.Shared.Services.OneToken
{
    public class OneTokenService : IOneTokenService
    {
        private readonly AppSettings _appSettings;

        public OneTokenService(IOptions<AppSettings> options)
        {
            _appSettings = options.Value;
        }

        public async Task<bool> TokenLogin(OneTokenLoginDto oneTokenLoginDto)
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(_appSettings.TokenLogin)
            };

            HttpResponseMessage response = await client.PostAsJsonAsync(client.BaseAddress, oneTokenLoginDto);

            if (response.IsSuccessStatusCode) return true;
            return false;
        }
    }
}