using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureApiKeyTests
{
	private const string KeyJson = """{"key": "00000000-0000-4000-8000-000000000001"}""";

	[Fact]
	public async Task Get_SendsGetAndReadsKey()
	{
		var call = await CaptureIeAsync((c, ct) => c.ApiKey.GetAsync(ct), KeyJson);
		call.ShouldBe(HttpMethod.Get, "/api/api-key");

		var key = await ReadMappedAsync((c, ct) => c.ApiKey.GetAsync(ct), KeyJson);
		key.Key.Should().Be("00000000-0000-4000-8000-000000000001");
	}

	[Fact]
	public async Task Regenerate_PostsWithoutBodyAndReadsNewKey()
	{
		var call = await CaptureIeAsync((c, ct) => c.ApiKey.RegenerateAsync(ct), KeyJson);
		call.ShouldBe(HttpMethod.Post, "/api/api-key");

		var key = await ReadMappedAsync((c, ct) => c.ApiKey.RegenerateAsync(ct), KeyJson);
		key.Key.Should().NotBeNullOrEmpty();
	}

	[Fact]
	public Task Regenerate_IsRefusedWhenReadOnly()
		=> ShouldRefuseIeAsync((c, ct) => c.ApiKey.RegenerateAsync(ct), "POST", "api/api-key");

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.ApiKey.GetAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:api-key");
}
