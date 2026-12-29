using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.FederalRegister.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.FederalRegister.HttpClients;

public sealed class FederalRegisterOpenApiHttpClient : IFederalRegisterOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://www.federalregister.gov/api/v1";

    public FederalRegisterOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(FederalRegisterOpenApiHttpClient), _config["FederalRegister:ClientBaseUrl"] ?? _prodBaseUrl,
            static url => new HttpClientOptions { BaseAddress = new Uri(url) }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(FederalRegisterOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(FederalRegisterOpenApiHttpClient));
    }
}
