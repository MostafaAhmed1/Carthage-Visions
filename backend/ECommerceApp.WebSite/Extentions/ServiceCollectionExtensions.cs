using System.Text.Json;

namespace ECommerceApp.WebSite.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiClient<TInterface, TImplementation>(this IServiceCollection services)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddScoped<TInterface>(sp =>
            {
                var client = sp.GetRequiredService<IHttpClientFactory>().CreateClient("AuthorizedClient");
                var options = sp.GetRequiredService<JsonSerializerOptions>();
                return ActivatorUtilities.CreateInstance<TImplementation>(sp, client, options);
            });

            return services;
        }
    }
}
