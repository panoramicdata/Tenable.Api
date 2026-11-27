using System.Net;
using System.Text.Json;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Test.Platform;

public class PlatformScannerTasksTests
{
	private const string ScannerUuid = "51f6a2bf-c2ea-478d-bffd-0a81cfe4529a";

	private const string DirectiveJson = """
		{"container_uuid": "4496ea88-1d4d-43e8-b373-973b0870fd7d", "uuid": "61cadb4c-a245-40d3-a77f-6a9001e8def4",
		 "sensor_uuid": "51f6a2bf-c2ea-478d-bffd-0a81cfe4529a", "owner_uuid": "2e9cecda-3821-4032-a093-ddd0cbd8b9b9", "type": "settings",
		 "status": "pending", "created": 1779167772838, "modified": 1779167772839, "results_blob_size": 0,
		 "options": {"settings": [{"setting": "backend_log_level", "value": "debug"}]}, "ttl": 604800, "id": "61cadb4c-a245-40d3-a77f-6a9001e8def4"}
		""";

	[Fact]
	public async Task SetLinkState_PutsLink()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SetLinkStateAsync(5, new ScannerLinkRequest { Link = 0 }, ct), "{}");
		call.ShouldBe(HttpMethod.Put, "/scanners/5/link", body: """{"link":0}""");
	}

	[Fact]
	public async Task ControlScan_PostsAction()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.ControlScanAsync(5, "007d0e76-fcec-455d-a5e2-fac16772560c", new ScanControlRequest { Action = ScanControlAction.Pause }, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/scanners/5/scans/007d0e76-fcec-455d-a5e2-fac16772560c/control", body: """{"action":"pause"}""");
	}

	[Fact]
	public async Task SendDirective_PostsDirectiveAndReadsResult()
	{
		var request = new ScannerDirective { Type = ScannerDirectiveType.Restart, Options = new ScannerDirectiveOptions { Hard = true, Idle = false } };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SendDirectiveAsync(Guid.Parse(ScannerUuid), request, ct), DirectiveJson);
		call.ShouldBe(HttpMethod.Post, "/scanners/" + ScannerUuid + "/directives", body: """{"type":"restart","options":{"hard":true,"idle":false}}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, ScannerDirectiveResult>((c, ct) => c.Platform.ScannerTasks.SendDirectiveAsync(Guid.Parse(ScannerUuid), request, ct), DirectiveJson);
		result.Options!.Settings!.Should().ContainSingle().Which.Value!.Value.GetString().Should().Be("debug");
		result.Should().BeEquivalentTo(
			new ScannerDirectiveResult
			{
				ContainerUuid = "4496ea88-1d4d-43e8-b373-973b0870fd7d",
				Uuid = "61cadb4c-a245-40d3-a77f-6a9001e8def4",
				SensorUuid = "51f6a2bf-c2ea-478d-bffd-0a81cfe4529a",
				OwnerUuid = "2e9cecda-3821-4032-a093-ddd0cbd8b9b9",
				Type = "settings",
				Status = "pending",
				Created = 1779167772838,
				Modified = 1779167772839,
				ResultsBlobSize = 0,
				Ttl = 604800,
				Id = "61cadb4c-a245-40d3-a77f-6a9001e8def4"
			},
			o => o.Excluding(r => r.Options));
		result.Options.Settings![0].Setting.Should().Be("backend_log_level");
	}

	[Fact]
	public async Task SendBulkDirective_PostsScannersAndReadsResults()
	{
		var request = new BulkScannerDirectiveRequest
		{
			AllScanners = "false",
			Scanners = [ScannerUuid],
			Directive = new ScannerDirective
			{
				Type = ScannerDirectiveType.Settings,
				Options = new ScannerDirectiveOptions { Settings = [new ScannerDirectiveSetting { Setting = "auto_update_delay", Value = JsonSerializer.SerializeToElement(24) }] }
			}
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SendBulkDirectiveAsync(request, ct), $"[{DirectiveJson}]");
		call.ShouldBe(HttpMethod.Post, "/scanners/bulk/directives", body: """{"all_scanners":"false","scanners":["51f6a2bf-c2ea-478d-bffd-0a81cfe4529a"],"directive":{"type":"settings","options":{"settings":[{"setting":"auto_update_delay","value":24}]}}}""");

		var results = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<ScannerDirectiveResult>>((c, ct) => c.Platform.ScannerTasks.SendBulkDirectiveAsync(request, ct), $"[{DirectiveJson}]");
		results.Should().ContainSingle().Which.Status.Should().Be("pending");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SendDirectiveAsync(Guid.Parse(ScannerUuid), new ScannerDirective { Type = ScannerDirectiveType.Restart }, ct), "POST", "scanners/" + ScannerUuid + "/directives");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SetLinkStateAsync(5, new ScannerLinkRequest { Link = 1 }, ct), "PUT", "scanners/5/link");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.ControlScanAsync(5, "s", new ScanControlRequest { Action = ScanControlAction.Stop }, ct), "POST", "scanners/5/scans/s/control");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerTasks.SendBulkDirectiveAsync(new BulkScannerDirectiveRequest { AllScanners = "true" }, ct), "POST", "scanners/bulk/directives");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ScannerTasks.ControlScanAsync(5, "missing", new ScanControlRequest { Action = ScanControlAction.Resume }, ct),
			HttpStatusCode.NotFound,
			"""{"message": "Scan not found"}""",
			"Scan not found");
}
