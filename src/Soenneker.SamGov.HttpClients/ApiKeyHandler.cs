using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.SamGov.HttpClients;

internal sealed class ApiKeyHandler(Uri endpoint, string apiKey) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.RequestUri = Authorize(request.RequestUri!);
        return base.SendAsync(request, cancellationToken);
    }

    internal Uri Authorize(Uri uri)
    {
        if (Uri.Compare(uri, endpoint, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) != 0)
            throw new InvalidOperationException("Refusing to send the SamGov API key to another origin.");

        var builder = new UriBuilder(uri);
        string query = builder.Query.TrimStart('?');
        foreach (string pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            if (Uri.UnescapeDataString(pair.Split('=', 2)[0]).Equals("api_key", StringComparison.OrdinalIgnoreCase))
                return uri;
        }

        builder.Query = (query.Length > 0 ? query + "&" : "") + "api_key=" + Uri.EscapeDataString(apiKey);
        return builder.Uri;
    }
}
