using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.FederalRegister.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.FederalRegister.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class FederalRegisterOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="FederalRegisterOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFederalRegisterOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IFederalRegisterOpenApiHttpClient, FederalRegisterOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FederalRegisterOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFederalRegisterOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IFederalRegisterOpenApiHttpClient, FederalRegisterOpenApiHttpClient>();

        return services;
    }
}
