using VirtualAccountPortal.Shared.Encryption;
using VirtualAccountPortal.Shared.Exceptions;
using VirtualAccountPortal.Shared.Services.ApiCaller.Interface;

namespace VirtualAccountPortal.Shared.Services.ApiCaller
{
    public class HttpClientWrapper : IHttpClientWrapper
    {
        private readonly IDecryptEncryptService _decryptEncryptService;

        public HttpClientWrapper(IDecryptEncryptService decryptEncryptService)
        {
            _decryptEncryptService = decryptEncryptService;
        }

        public async Task<T> GetAsyncItem<T>(string BaseUrl, string EndpointUrl)
        {
            try
            {
                using (var _client = new HttpClient())
                {
                    _client.BaseAddress = new Uri(BaseUrl);
                    var response = await _client.GetAsync(EndpointUrl);
                    //if (response.IsSuccessStatusCode)
                    //{
                    var content = await response.Content.ReadAsStringAsync();
                    var Item = JsonConvert.DeserializeObject<T>(content);
                    return Item;
                    //}
                }
            }
            catch (CustomException ex)
            {
                throw ex;
            }
        }

        public async Task<List<T>> GetAsync<T>(string BaseUrl, string EndpointUrl)
        {
            using var _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
            var response = await _client.GetAsync(EndpointUrl);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var Item = JsonConvert.DeserializeObject<List<T>>(content);
                return Item;
            }
            throw new CustomException(response.ReasonPhrase);
        }

        public async Task<T> PostAsync<T>(string BaseUrl, string Endpointurl, object body)
        {
            using var _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(Endpointurl, content);
            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();
                var Item = JsonConvert.DeserializeObject<T>(Content);
                return Item;
            }
            return default;
        }

        public async Task<T> PostXMLContentAsync<T>(string BaseUrl, string Endpointurl, object body)
        {
            using var _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "text/xml");
            var response = await _client.PostAsync(Endpointurl, content);
            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();
                var Item = JsonConvert.DeserializeObject<T>(Content);
                return Item;
            }
            return default;
        }

        public async Task<T> PostAsyncEncrypted<T>(string BaseUrl, string Endpointurl, object body)
        {
            try
            {

            using var _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
            var json = JsonConvert.SerializeObject(body);
            var encryptRequest = _decryptEncryptService.Encrypt(json);
            var newJson = new { data = encryptRequest };
            var convertedNewJson = JsonConvert.SerializeObject(newJson);
            var content = new StringContent(convertedNewJson, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(Endpointurl, content);
            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();
                var decryptedResponse = _decryptEncryptService.Decrypt(Content);
                var Item = JsonConvert.DeserializeObject<T>(decryptedResponse);
                return Item;
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            return default;
            }
            catch (System.Exception ex)
            {

                throw;
            }
        }

        public async Task<T> GetAsyncEncrypted<T>(string BaseUrl, string Endpointurl)
        {
            using var _client = new HttpClient();
            _client.BaseAddress = new Uri(BaseUrl);
            //var json = JsonConvert.SerializeObject(body);
            //var encryptRequest = ExternalEncryption.Encrypt(json, secret, iv);
            //var newJson = new { data = encryptRequest };
            //var convertedNewJson = JsonConvert.SerializeObject(newJson);
            //var content = new StringContent(convertedNewJson, Encoding.UTF8, "application/json");
            var response = await _client.GetAsync(Endpointurl);
            if (response.IsSuccessStatusCode)
            {
                var Content = await response.Content.ReadAsStringAsync();
                var decryptedResponse = _decryptEncryptService.Decrypt(Content);
                var Item = JsonConvert.DeserializeObject<T>(decryptedResponse);
                return Item;
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            throw new CustomException(response.ReasonPhrase);
        }
    }
}