using System;
using System.Linq;
using System.Threading.Tasks;
using Soenneker.SamGov.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.SamGov.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class SamGovOpenApiHttpClientTests : HostedUnitTest
{
    private readonly ISamGovOpenApiHttpClient _httpclient;

    public SamGovOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<ISamGovOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.sam.gov/opportunities");
        await Assert.That(client.DefaultRequestHeaders.Authorization).IsNull();
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }

    [Test]
    public async Task ProtectsTheQueryKey()
    {
        var host = new Uri("https://example.invalid");
        using var handler = new ApiKeyHandler(host, "key+value");
        Uri result = handler.Authorize(new Uri(host, "/test?page=3"));
        await Assert.That(result.Query).IsEqualTo("?page=3&api_key=key%2Bvalue");
        await Assert.That(handler.Authorize(result)).IsEqualTo(result);
        await Assert.That(() => handler.Authorize(new Uri("https://different.invalid/"))).Throws<InvalidOperationException>();
    }
}
