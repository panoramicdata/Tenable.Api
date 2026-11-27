using System.Net;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Test.Platform;

public class PlatformApiSecurityTests
{
	private const string Path = "/access-control/v1/api-security-settings";

	private const string SettingsJson = """{"allowed_ipv4_addresses": "198.51.100.1-198.51.100.5, 203.0.113.0/24, 192.0.2.0", "allowed_ipv6_addresses": "2001:db8::1"}""";

	[Fact]
	public async Task Get_GetsAndReadsSettings()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ApiSecurity.GetAsync(ct), SettingsJson);
		call.ShouldBe(HttpMethod.Get, Path);

		var settings = await ReadWhenReadOnlyAsync<TenableCloudClient, ApiSecuritySettings>((c, ct) => c.Platform.ApiSecurity.GetAsync(ct), SettingsJson);
		settings.Should().BeEquivalentTo(new ApiSecuritySettings
		{
			AllowedIpv4Addresses = "198.51.100.1-198.51.100.5, 203.0.113.0/24, 192.0.2.0",
			AllowedIpv6Addresses = "2001:db8::1"
		});
	}

	[Fact]
	public async Task Update_PutsSettings()
	{
		var request = new ApiSecuritySettings { AllowedIpv4Addresses = "192.0.2.0/24", AllowedIpv6Addresses = "" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ApiSecurity.UpdateAsync(request, ct), "{}");
		call.ShouldBe(HttpMethod.Put, Path, body: """{"allowed_ipv4_addresses":"192.0.2.0/24","allowed_ipv6_addresses":""}""");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ApiSecurity.UpdateAsync(request, ct), "PUT", Path);
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ApiSecurity.GetAsync(ct),
			HttpStatusCode.Forbidden,
			"""{"statusCode": 403, "error": "Forbidden", "message": "You do not have permission"}""",
			"You do not have permission");
}
