namespace VirtualAccountPortal.Shared.Services.ApiCaller.Interface
{
    public interface IHttpClientWrapper
    {
        Task<T> GetAsyncItem<T>(string BaseUrl, string EndpointUrl);

        Task<List<T>> GetAsync<T>(string BaseUrl, string EndpointUrl);

        Task<T> PostAsync<T>(string BaseUrl, string Endpointurl, object body);

        Task<T> PostXMLContentAsync<T>(string BaseUrl, string Endpointurl, object body);

        Task<T> PostAsyncEncrypted<T>(string BaseUrl, string Endpointurl, object body);

        Task<T> GetAsyncEncrypted<T>(string BaseUrl, string Endpointurl);
    }
}