using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureLicenseTests
{
	private const string LicenseJson = """
		{"customerName": "Example Company", "maxActiveUserCount": 1000, "currentActiveUserCount": 640, "expirationDateUTC": "2027-06-30T00:00:00Z",
		"inAppEula": true, "type": "PROD", "features": ["ioe", "ioa"], "containerUuid": "c3d8423d-ff41-42f7-b3ce-4a4522d29a1c",
		"activationCode": "FAKE-CODE", "productAssociation": "tenable-one", "maxUsersReachedStartingDate": "2026-11-01T00:00:00Z", "gracePeriod": 30}
		""";

	[Fact]
	public async Task Get_SendsGetAndReadsLicense()
	{
		var call = await CaptureIeAsync((c, ct) => c.License.GetAsync(ct), LicenseJson);
		call.ShouldBe(HttpMethod.Get, "/api/license");

		var license = await ReadMappedAsync((c, ct) => c.License.GetAsync(ct), LicenseJson);
		license.ExpirationDate.Should().Be(new DateTimeOffset(2027, 6, 30, 0, 0, 0, TimeSpan.Zero));
		license.Features.Should().Equal("ioe", "ioa");
	}

	[Fact]
	public async Task Upload_PostsLicenseAndIsRefusedWhenReadOnly()
	{
		var request = new LicenseUploadRequest { License = "FAKE-LICENSE" };
		var call = await CaptureIeAsync((c, ct) => c.License.UploadAsync(request, ct), LicenseJson);
		call.ShouldBe(HttpMethod.Post, "/api/license", body: """{"license":"FAKE-LICENSE"}""");

		await ShouldRefuseIeAsync((c, ct) => c.License.UploadAsync(request, ct), "POST", "api/license");
	}

	[Fact]
	public async Task GetProductAssociation_SendsGetAndReadsAssociation()
	{
		const string Json = """{"productAssociation": "tenable-one"}""";
		var call = await CaptureIeAsync((c, ct) => c.License.GetProductAssociationAsync(ct), Json);
		call.ShouldBe(HttpMethod.Get, "/api/license/product-association");

		var association = await ReadMappedAsync((c, ct) => c.License.GetProductAssociationAsync(ct), Json);
		association.ProductAssociation.Should().Be("tenable-one");
	}

	[Fact]
	public Task Upload_BadRequest_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.License.UploadAsync(new LicenseUploadRequest { License = "x" }, ct), HttpStatusCode.BadRequest, "Invalid license");
}
