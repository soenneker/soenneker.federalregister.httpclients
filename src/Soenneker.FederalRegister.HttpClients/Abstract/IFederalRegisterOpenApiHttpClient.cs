using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.FederalRegister.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for FederalRegister.
/// </summary>
public interface IFederalRegisterOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached FederalRegister client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
