using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.WebAppScanning;

public class WasApplicationsTests
{
	[Fact]
	public async Task Add_PostsArray()
	{
		WasApplicationRequest[] applications = [new WasApplicationRequest { UserDefinedName = "Shop", Url = "https://shop.example.com:8443/app", Tags = ["t1"] }];
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Applications.AddAsync(applications, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/api/v2/was/applications", body: """[{"user_defined_name":"Shop","url":"https://shop.example.com:8443/app","tags":["t1"]}]""");
	}

	[Fact]
	public Task Add_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Applications.AddAsync([new WasApplicationRequest { UserDefinedName = "x", Url = "https://x.example.com" }], ct), "POST", "api/v2/was/applications");

	[Fact]
	public Task ApplicationRejected_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Applications.AddAsync([new WasApplicationRequest { UserDefinedName = "x", Url = "nope" }], ct),
			HttpStatusCode.BadRequest,
			"""{"error": "Invalid URL"}""",
			"Invalid URL");
}
