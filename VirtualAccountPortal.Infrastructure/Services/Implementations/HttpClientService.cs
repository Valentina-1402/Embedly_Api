namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class HttpClientService : IHttpClientService
    {
        public HttpClientService()
        {
        }

        public async Task<HttpResponseMessage> GetAsync(string baseUrl, string referenceUrl)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, certChain, policyErrors) => true;

            using var client = new HttpClient(handler);

            // Validate and sanitize input parameters
            if (Uri.TryCreate(new Uri(baseUrl), referenceUrl, out Uri url))
            {
                var request = await client.GetAsync(url);
                return request;
            }
            else
            {
                // Handle invalid URL case
                throw new ArgumentException("Invalid URL");
            }
        }

        private static StringContent SerializeModel<T>(T model)
        {
            StringContent content;
            var jObj = string.Empty;

            if (model != null)
                jObj = JsonConvert.SerializeObject(model);

            content = new StringContent(jObj, Encoding.UTF8, "application/json");
            return content;
        }

        public async Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl, string token)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            var url = $"{baseUrl}/{refUrl}";
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");

            var content = SerializeModel(model);
            var request = await client.PostAsync(url, content);
            return request;
        }

        public async Task<HttpResponseMessage> PostDocAsync<T>(T model, string baseUrl, string accept, string contentType, string auth, string signature, string email)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            //var clientgh = new System.Net.Http.HttpClient();
            //clientgh.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //clientgh.DefaultRequestHeaders.Add("Authorization", String.Format("Basic {0}", _CredentialBase64));

            using var client = new HttpClient(handler);
            var url = baseUrl;

            var content = SerializeModel(model);
            var request = await client.PostAsync(url, content);
            return request;
        }

        public async Task<HttpResponseMessage> GetAsync(string baseUrl, string referenceUrl, string token)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            string url = $"{baseUrl}/{referenceUrl}";

            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");

            var request = await client.GetAsync(url);
            return request;
        }

        public async Task<HttpResponseMessage> PatchAsync<T>(T model, string baseUrl, string refUrl, string token)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            var url = $"{baseUrl}/{refUrl}";
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");

            var content = SerializeModel(model);
            var request = await client.PatchAsync(url, content);
            return request;
        }

        public async Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            var url = $"{baseUrl}/{refUrl}";
            //if (!string.IsNullOrWhiteSpace(token))
            //    client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");

            var content = SerializeModel(model);
            var request = await client.PostAsync(url, content);
            return request;
        }

        public async Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl, string apiHeaderKey, string apiHeaderValue)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            if (apiHeaderKey != null && apiHeaderValue != null)
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(apiHeaderKey, apiHeaderValue);
            }
            var url = $"{baseUrl}/{refUrl}";
            //if (!string.IsNullOrWhiteSpace(token))
            //    client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Bearer {token}");

            var content = SerializeModel(model);
            var request = await client.PostAsync(url, content);
            return request;
        }

        public async Task<HttpResponseMessage> GetAsync(string baseUrl, string refUrl, string apiHeaderKey = null, string apiHeaderValue = null)
        {
            var handler = new HttpClientHandler();
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback =
            (httpRequestMessage, cert, cetChain, policyErrors) =>
            {
                return true;
            };

            using var client = new HttpClient(handler);
            string url = $"{baseUrl}/{refUrl}";

            if (!string.IsNullOrWhiteSpace(apiHeaderValue))
                client.DefaultRequestHeaders.TryAddWithoutValidation(apiHeaderKey, apiHeaderValue);

            var request = await client.GetAsync(url);
            return request;
        }
    }
}