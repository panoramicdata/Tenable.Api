using System.Net;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Test.Platform;

public class PlatformScannerProfilesTests
{
	private const string ProfileId = "0b1bee7a-8bf9-4437-acff-935c1e71ee23";
	private const string ScannerUuid = "b2c3d4e5-f6a7-8901-bcde-f12345678901";
	private const string RequestStatusId = "c2e286d0-fe88-47ce-ba57-1c8e8a69eeb2";
	private const string AcceptedJson = """{"message": "Request has been received.", "request_status_id": "c2e286d0-fe88-47ce-ba57-1c8e8a69eeb2"}""";
	private const string RequestJson = """{"profile_uuid":"0b1bee7a-8bf9-4437-acff-935c1e71ee23","scanner_uuids":["b2c3d4e5-f6a7-8901-bcde-f12345678901"]}""";

	[Fact]
	public async Task GetRequestStatus_ReadsStatus()
	{
		const string Response = """
			{"container_uuid": "c050dec4-78a7-4d9a-9905-ab9cb3757766", "type": "service-scanner-bulk-operation",
			 "id": "e0ab9f07-dd4e-4891-9eed-01b47db5ead6", "status": "completed", "created": 1769886594, "modified": 1769886595, "expiration": 1769888394}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerProfiles.GetRequestStatusAsync(Guid.Parse(RequestStatusId), ct), Response);
		call.ShouldBe(HttpMethod.Get, "/scanners/request-status/" + RequestStatusId);

		var status = await ReadWhenReadOnlyAsync<TenableCloudClient, ScannerRequestStatus>((c, ct) => c.Platform.ScannerProfiles.GetRequestStatusAsync(Guid.Parse(RequestStatusId), ct), Response);
		status.Should().BeEquivalentTo(new ScannerRequestStatus
		{
			ContainerUuid = "c050dec4-78a7-4d9a-9905-ab9cb3757766",
			Type = "service-scanner-bulk-operation",
			Id = "e0ab9f07-dd4e-4891-9eed-01b47db5ead6",
			Status = "completed",
			Created = DateTimeOffset.FromUnixTimeSeconds(1769886594),
			Modified = DateTimeOffset.FromUnixTimeSeconds(1769886595),
			Expiration = DateTimeOffset.FromUnixTimeSeconds(1769888394)
		});
	}

	[Fact]
	public async Task Assign_PostsScanners()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerProfiles.AssignAsync(Request(), ct), AcceptedJson);
		call.ShouldBe(HttpMethod.Post, "/scanners/scanners/bulkAssignToProfile", body: RequestJson);

		var accepted = await TestClient.ReadAsync<TenableCloudClient, BulkRequestAccepted>((c, ct) => c.Platform.ScannerProfiles.AssignAsync(Request(), ct), AcceptedJson);
		accepted.Should().BeEquivalentTo(new BulkRequestAccepted { Message = "Request has been received.", RequestStatusId = Guid.Parse(RequestStatusId) });
	}

	[Fact]
	public async Task Unassign_DeletesWithBody()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerProfiles.UnassignAsync(Request(), ct), AcceptedJson);
		call.ShouldBe(HttpMethod.Delete, "/scanners/scanners/bulkAssignToProfile", body: RequestJson);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerProfiles.AssignAsync(Request(), ct), "POST", "scanners/scanners/bulkAssignToProfile");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerProfiles.UnassignAsync(Request(), ct), "DELETE", "scanners/scanners/bulkAssignToProfile");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ScannerProfiles.AssignAsync(new ScannerProfileAssignmentRequest(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "profile_uuid is required"}""",
			"profile_uuid is required");

	private static ScannerProfileAssignmentRequest Request() => new() { ProfileUuid = Guid.Parse(ProfileId), ScannerUuids = [Guid.Parse(ScannerUuid)] };
}
