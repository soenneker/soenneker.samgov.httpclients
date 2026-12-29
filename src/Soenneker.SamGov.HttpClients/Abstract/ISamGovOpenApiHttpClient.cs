using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.SamGov.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for SamGov.
/// </summary>
public interface ISamGovOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached SamGov client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
