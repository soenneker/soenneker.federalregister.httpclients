using System.Linq;
using System.Threading.Tasks;
using Soenneker.FederalRegister.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.FederalRegister.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FederalRegisterOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IFederalRegisterOpenApiHttpClient _httpclient;

    public FederalRegisterOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IFederalRegisterOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://www.federalregister.gov/api/v1");
        await Assert.That(client.DefaultRequestHeaders.Authorization).IsNull();
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
