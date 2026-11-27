using System.Net;
using Tenable.Api.Platform.Models.Scanners;
using static Tenable.Api.Test.Support.PlatformScannersTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformScannersTests
{
	[Fact]
	public async Task List_ReadsScanners()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.ListAsync(ct), ScannerListJson);
		call.ShouldBe(HttpMethod.Get, "/scanners");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, ScannerList>((c, ct) => c.Platform.Scanners.ListAsync(ct), ScannerListJson);
		list.Scanners.Should().ContainSingle().Which.ShouldBePlatformProductionScanner();
	}

	[Fact]
	public async Task Get_ReadsScanner()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.GetAsync(597670, ct), ScannerJson);
		call.ShouldBe(HttpMethod.Get, "/scanners/597670");

		var scanner = await TestClient.ReadAsync<TenableCloudClient, Scanner>((c, ct) => c.Platform.Scanners.GetAsync(597670, ct), ScannerJson);
		scanner.ShouldBePlatformProductionScanner();

		var cloud = await TestClient.ReadAsync<TenableCloudClient, Scanner>((c, ct) => c.Platform.Scanners.GetAsync(1, ct), """{"id": 1, "last_connect": null, "license": null}""");
		cloud.LastConnect.Should().BeNull("a scanner that never connected has no last connection");
		cloud.License.Should().BeNull();
	}

	[Fact]
	public async Task Update_PutsChangesAndReadsResult()
	{
		const string Response = """
			{"owner_uuid": "a1b2c3d4-e5f6-7890-abcd-ef1234567890", "created": 1768385655453, "modified": 1784923891493,
			 "container_uuid": "e5f6a7b8-c9d0-1234-ef56-7890abcdef12", "uuid": "b2c3d4e5-f6a7-8901-bcde-f12345678901", "id": 597670,
			 "name": "Renamed", "type": "remote", "distributed": true, "network_name": "Default", "default_permissions": 16, "shared": 1,
			 "user_permissions": 128, "key": "fake-linking-key", "status": "on", "linked": 1, "last_connect": 1781341356052,
			 "max_tasks": 13, "max_targets": 399, "task_max_targets": 256, "settings_pending": false, "restart_pending": true,
			 "network_id": "00000000-0000-0000-0000-000000000000", "created_in_seconds": 1768385655, "modified_in_seconds": 1784923891,
			 "system": false, "scanner_scanner": true, "system_group_scanner": false, "system_scanner_scanner": false,
			 "system_webapp_scanner": false, "pvs": false, "given_nessus_updates": true, "industrial_security": false, "webapp": false,
			 "lce": false, "aws": false, "cloud_group": false, "active_directory": false, "can_factory_reset": true}
			""";
		var request = new ScannerUpdateRequest { Name = "Renamed", ForcePluginUpdate = 1, ForceUiUpdate = 0, FinishUpdate = 1, RegistrationCode = "fake-code", AwsUpdateInterval = 30 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.UpdateAsync(597670, request, ct), Response);
		call.ShouldBe(HttpMethod.Put, "/scanners/597670", body: """{"name":"Renamed","force_plugin_update":1,"force_ui_update":0,"finish_update":1,"registration_code":"fake-code","aws_update_interval":30}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, ScannerUpdateResult>((c, ct) => c.Platform.Scanners.UpdateAsync(597670, new ScannerUpdateRequest(), ct), Response);
		result.Should().BeEquivalentTo(ExpectedUpdateResult);
	}

	[Fact]
	public async Task Delete_DeletesScanner()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.DeleteAsync(597670, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, "/scanners/597670");
	}

	[Fact]
	public async Task GetAwsTargets_ReadsTarget()
	{
		const string Response = """{"scanner_id": 5, "instance_id": "i-0abc", "private_ip": "192.0.2.20", "public_ip": "198.51.100.20", "state": "running", "zone": "us-east-1a", "type": "t2.small", "name": "web"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.GetAwsTargetsAsync(5, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/scanners/5/aws-targets");

		var target = await TestClient.ReadAsync<TenableCloudClient, AwsTarget>((c, ct) => c.Platform.Scanners.GetAwsTargetsAsync(5, ct), Response);
		target.Should().BeEquivalentTo(new AwsTarget { ScannerId = 5, InstanceId = "i-0abc", PrivateIp = "192.0.2.20", PublicIp = "198.51.100.20", State = "running", Zone = "us-east-1a", Type = "t2.small", Name = "web" });
	}

	[Fact]
	public async Task GetKey_EscapesIdAndReadsKey()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.GetKeyAsync("a/b", ct), """{"key": "fake-key"}""");
		call.ShouldBe(HttpMethod.Get, "/scanners/a%2Fb/key");

		var key = await TestClient.ReadAsync<TenableCloudClient, ScannerKey>((c, ct) => c.Platform.Scanners.GetKeyAsync("597670", ct), """{"key": "fake-key"}""");
		key.Key.Should().Be("fake-key");
	}

	[Fact]
	public async Task ListScans_ReadsRunningScans()
	{
		const string Response = """
			{"scans": [{"scan_id": 36, "scanner_uuid": "00000000-0000-0000-0000-00000000000000000000000000001", "name": "Basic Scan",
			  "status": "pending", "id": "007d0e76-fcec-455d-a5e2-fac16772560c", "user": "API Demo User",
			  "user_uuid": "1fb43a88-2240-4d7e-a46a-dd655fa59398", "last_modification_date": 1766870121, "start_time": 1766870121,
			  "remote": true, "network_id": "6be6cbfe-2c4b-4f3c-b959-127362d2dcce"}]}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.ListScansAsync(5, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/scanners/5/scans");

		var scans = await TestClient.ReadAsync<TenableCloudClient, RunningScanList>((c, ct) => c.Platform.Scanners.ListScansAsync(5, ct), Response);
		scans.Scans.Should().ContainSingle().Which.Should().BeEquivalentTo(new RunningScan
		{
			ScanId = 36,
			ScannerUuid = "00000000-0000-0000-0000-00000000000000000000000000001",
			Name = "Basic Scan",
			Status = "pending",
			Id = "007d0e76-fcec-455d-a5e2-fac16772560c",
			User = "API Demo User",
			UserUuid = "1fb43a88-2240-4d7e-a46a-dd655fa59398",
			LastModificationDate = Epoch(1766870121),
			StartTime = Epoch(1766870121),
			Remote = true,
			NetworkId = "6be6cbfe-2c4b-4f3c-b959-127362d2dcce"
		});
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.UpdateAsync(5, new ScannerUpdateRequest(), ct), "PUT", "scanners/5");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Scanners.DeleteAsync(5, ct), "DELETE", "scanners/5");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Scanners.GetAsync(99, ct),
			HttpStatusCode.NotFound,
			"""{"statusCode": 404, "error": "Not Found", "message": "Scanner 99 not found"}""",
			"Scanner 99 not found");

	private static readonly ScannerUpdateResult ExpectedUpdateResult = new()
	{
		OwnerUuid = "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
		Created = 1768385655453,
		Modified = 1784923891493,
		ContainerUuid = "e5f6a7b8-c9d0-1234-ef56-7890abcdef12",
		Uuid = "b2c3d4e5-f6a7-8901-bcde-f12345678901",
		Id = 597670,
		Name = "Renamed",
		Type = "remote",
		Distributed = true,
		NetworkName = "Default",
		DefaultPermissions = 16,
		Shared = 1,
		UserPermissions = 128,
		Key = "fake-linking-key",
		Status = "on",
		Linked = 1,
		LastConnect = 1781341356052,
		MaxTasks = 13,
		MaxTargets = 399,
		TaskMaxTargets = 256,
		SettingsPending = false,
		RestartPending = true,
		NetworkId = "00000000-0000-0000-0000-000000000000",
		CreatedInSeconds = Epoch(1768385655),
		ModifiedInSeconds = Epoch(1784923891),
		System = false,
		ScannerScanner = true,
		SystemGroupScanner = false,
		SystemScannerScanner = false,
		SystemWebappScanner = false,
		Pvs = false,
		GivenNessusUpdates = true,
		IndustrialSecurity = false,
		Webapp = false,
		Lce = false,
		Aws = false,
		CloudGroup = false,
		ActiveDirectory = false,
		CanFactoryReset = true
	};
}
