using System.Net;
using System.Text;
using Tenable.Api.Enclave.Models;
using Tenable.Api.Models;

namespace Tenable.Api.Test.Enclave;

public class EnclaveLicenseTests
{
	private const string Path = "/public/platform/ls/api/v1/license";

	[Fact]
	public async Task Get_ReadsLicense()
	{
		const string Blade = """{"enabled": true, "mode": "standard", "limit": 100, "expiration": "2027-01-01", "expiration_epoch": 1798761600, "features": {"sbom": true}, "status": "Valid"}""";
		const string Response = $$"""
			{"activation_code": "FAKE-CODE", "type": "subscription", "name": "Example Org", "namespace": "enclave", "id": "lic-1",
			 "cluster_id": "cluster-1", "license_by": "cluster_id", "customer_id": 1234, "expiration": "2027-01-01",
			 "expiration_epoch": 1798761600, "comment": "c", "eval": 0, "update_url": "https://updates.example.com",
			 "update_login": "updater", "update_password": "fake-password", "pendo_api_key": "fake-pendo", "last_updated": "2026-11-01",
			 "status": "Valid", "blades": {"sc": {{Blade}}, "consec": {{Blade}}, "was": null} }
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.License.GetAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, Path);

		var license = await ReadWhenReadOnlyAsync<TenableEnclaveClient, EnclaveLicense>((c, ct) => c.License.GetAsync(ct), Response);
		license.Blades!.SecurityCenter!.Features["sbom"].GetBoolean().Should().BeTrue();
		license.Should().BeEquivalentTo(
			new
			{
				ActivationCode = "FAKE-CODE",
				Type = "subscription",
				Name = "Example Org",
				Namespace = "enclave",
				Id = "lic-1",
				ClusterId = "cluster-1",
				LicenseBy = "cluster_id",
				CustomerId = 1234L,
				Expiration = "2027-01-01",
				ExpirationEpoch = 1798761600L,
				Comment = "c",
				Eval = 0,
				UpdateUrl = "https://updates.example.com",
				UpdateLogin = "updater",
				UpdatePassword = "fake-password",
				PendoApiKey = "fake-pendo",
				LastUpdated = "2026-11-01",
				Status = "Valid"
			});
		license.Blades.ContainerSecurity.Should().BeEquivalentTo(
			new { Enabled = true, Mode = "standard", Limit = 100L, Expiration = "2027-01-01", ExpirationEpoch = 1798761600L, Status = "Valid" });
		license.Blades.WebAppScanning.Should().BeNull();
	}

	[Fact]
	public async Task GetUtilization_ReadsUsage()
	{
		const string Response = """
			{"activation_code": "FAKE-CODE", "expiration": "2027-01-01", "last_updated": "2026-11-01", "id": "lic-1", "cluster_id": "cluster-1",
			 "license_by": "namespace_id", "status": "Valid",
			 "blades": {"was": {"enabled": true, "limit": 50, "used": 20, "remaining": 30, "last_updated": "2026-11-01T00:00:00Z", "expiration": "2027-01-01", "status": "Exceeded"}}}
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.License.GetUtilizationAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, Path + "/utilization");

		var usage = await TestClient.ReadAsync<TenableEnclaveClient, LicenseUtilization>((c, ct) => c.License.GetUtilizationAsync(ct), Response);
		usage.Should().BeEquivalentTo(new LicenseUtilization
		{
			ActivationCode = "FAKE-CODE",
			Expiration = "2027-01-01",
			LastUpdated = "2026-11-01",
			Id = "lic-1",
			ClusterId = "cluster-1",
			LicenseBy = "namespace_id",
			Status = "Valid",
			Blades = new LicenseBlades<LicenseBladeUtilization>
			{
				WebAppScanning = new LicenseBladeUtilization { Enabled = true, Limit = 50, Used = 20, Remaining = 30, LastUpdated = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), Expiration = "2027-01-01", Status = "Exceeded" }
			}
		});
	}

	[Fact]
	public async Task Upload_PutsFileAndIsRefusedWhenReadOnly()
	{
		var request = new LicenseUploadRequest { File = new TenableFile("license.key", Encoding.UTF8.GetBytes("FAKE-LICENSE"), "text/plain") };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.License.UploadAsync(request, ct), """{"message": "License updated"}""");
		call.Method.Should().Be(HttpMethod.Put);
		call.Uri.AbsolutePath.Should().Be(Path);
		call.ContentType.Should().Be("multipart/form-data");
		call.Parts.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Name = "file", FileName = "license.key", ContentType = "text/plain", Text = "FAKE-LICENSE" });

		var result = await TestClient.ReadAsync<TenableEnclaveClient, MessageResult>((c, ct) => c.License.UploadAsync(request, ct), """{"message": "License updated"}""");
		result.Message.Should().Be("License updated");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.License.UploadAsync(request, ct), "PUT", Path);
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.License.GetAsync(ct),
			HttpStatusCode.BadRequest,
			"""{"error": {"message": "No license installed"}}""",
			"No license installed");
}
