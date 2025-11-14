namespace VirtualAccountPortal.Shared.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSharedServices(this IServiceCollection services)
        {
            //services.AddTransient<IAzureStorage, AzureStorage>();
            //services.AddScoped<ICacheService, CacheService>();
            //services.AddScoped<IHttpClientWrapper, HttpClientWrapper>();

            return services;
        }
    }
}