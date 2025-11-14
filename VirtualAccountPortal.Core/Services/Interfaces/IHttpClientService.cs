namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IHttpClientService
    {
        Task<HttpResponseMessage> GetAsync(string baseUrl, string referenceUrl);

        Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl, string token);

        Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl);

        Task<HttpResponseMessage> PostAsync<T>(T model, string baseUrl, string refUrl, string apiHeaderKey = null, string apiHeaderValue = null);

        Task<HttpResponseMessage> PatchAsync<T>(T model, string baseUrl, string refUrl, string token);

        Task<HttpResponseMessage> GetAsync(string baseUrl, string referenceUrl, string token);

        Task<HttpResponseMessage> GetAsync(string baseUrl, string refUrl, string apiHeaderKey = null, string apiHeaderValue = null);

        Task<HttpResponseMessage> PostDocAsync<T>(T model, string baseUrl, string accept, string contentType, string auth, string signature, string email);
    }
}