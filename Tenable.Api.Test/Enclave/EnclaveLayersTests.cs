using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveLayersTests
{
	private const string LayerJson = """
		{"layer_id": "1c2d3e4f-0000-4000-8000-000000000001", "asset_id": "8f14e45f-ceea-467a-9575-4f1b3d6e5a10",
		 "asset_ids": ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"], "package_ids": ["5a6b7c8d-0000-4000-8000-000000000002"],
		 "images_count": 3, "registry_urls": ["registry.example.com"], "layer_index": 2, "layer_indexes": [2, 4],
		 "info": "RUN apt-get install curl", "size": 2048, "digest": "sha256:cc33",
		 "vulns": {"CRITICAL": 1, "HIGH": 2, "MEDIUM": 3, "LOW": 4, "INFO": 5}, "last_seen": "2026-11-01T00:00:00Z",
		 "created_at": "2026-10-01T00:00:00Z", "vulns_count": 15, "scan_sources": ["registry", null], "registry_types": ["HARBOR"],
		 "pipeline_types": ["github"], "pipeline_names": ["build"]}
		""";

	[Fact]
	public async Task Search_PostsQueryAndReadsLayers()
	{
		var page = await ShouldSearchEnclaveGridAsync<ContainerLayer>("layers", (c, r, ct) => c.Layers.SearchAsync(r, ct), (c, r, ct) => c.Layers.CountAsync(r, ct), LayerJson);

		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new ContainerLayer
		{
			LayerId = "1c2d3e4f-0000-4000-8000-000000000001",
			AssetId = "8f14e45f-ceea-467a-9575-4f1b3d6e5a10",
			AssetIds = ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"],
			PackageIds = ["5a6b7c8d-0000-4000-8000-000000000002"],
			ImagesCount = 3,
			RegistryUrls = ["registry.example.com"],
			LayerIndex = 2,
			LayerIndexes = [2, 4],
			Info = "RUN apt-get install curl",
			Size = 2048,
			Digest = "sha256:cc33",
			Vulns = new SeverityCounts { Critical = 1, High = 2, Medium = 3, Low = 4, Info = 5 },
			LastSeen = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			CreatedAt = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
			VulnsCount = 15,
			ScanSources = ["registry", null],
			RegistryTypes = ["HARBOR"],
			PipelineTypes = ["github"],
			PipelineNames = ["build"]
		});
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Layers.SearchAsync(new SearchRequest(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Invalid filter property"}""",
			"Invalid filter property");
}
