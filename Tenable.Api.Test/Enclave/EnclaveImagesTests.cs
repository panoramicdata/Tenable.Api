using System.Net;
using System.Text;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveImagesTests
{
	private const string ImageJson = """
		{"asset_id": "8f14e45f-ceea-467a-9575-4f1b3d6e5a10", "name": "library/nginx", "image_url": "registry.example.com/library/nginx:1.27",
		 "registry_url": "registry.example.com", "registry_type": "HARBOR", "repository_name": "library/nginx", "tag": "1.27",
		 "image_id": "sha256:aa11", "digest": "sha256:bb22", "operating_system": "linux", "distribution": "debian",
		 "built_at": "2026-10-01T00:00:00Z", "imported_at": "2026-10-02T00:00:00Z", "last_updated": "2026-10-03T00:00:00Z",
		 "last_scanned": "2026-10-04T00:00:00Z", "architecture": "amd64", "image_labels": ["maintainer=ops"], "exposed_ports": ["80/tcp"],
		 "environment_variables": ["PATH=/usr/bin"], "commands": ["nginx -g"], "entry_points": ["/docker-entrypoint.sh"],
		 "volumes": ["/data"], "tags": ["1.27", "latest"], "image_size": 76300000, "image_size_with_units": "72.8 MB", "vulns_count": 12,
		 "base_image": "debian:12", "policy_status": "FAILED", "policy": "No criticals", "pipeline_name": "build", "pipeline_type": "github",
		 "scan_source": "registry"}
		""";

	[Fact]
	public async Task Search_PostsQueryAndReadsImages()
	{
		var page = await ShouldSearchEnclaveGridAsync<ContainerImage>("images", (c, r, ct) => c.Images.SearchAsync(r, ct), (c, r, ct) => c.Images.CountAsync(r, ct), ImageJson);

		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new ContainerImage
		{
			AssetId = "8f14e45f-ceea-467a-9575-4f1b3d6e5a10",
			Name = "library/nginx",
			ImageUrl = "registry.example.com/library/nginx:1.27",
			RegistryUrl = "registry.example.com",
			RegistryType = "HARBOR",
			RepositoryName = "library/nginx",
			Tag = "1.27",
			ImageId = "sha256:aa11",
			Digest = "sha256:bb22",
			OperatingSystem = "linux",
			Distribution = "debian",
			BuiltAt = Day(1),
			ImportedAt = Day(2),
			LastUpdated = Day(3),
			LastScanned = Day(4),
			Architecture = "amd64",
			ImageLabels = ["maintainer=ops"],
			ExposedPorts = ["80/tcp"],
			EnvironmentVariables = ["PATH=/usr/bin"],
			Commands = ["nginx -g"],
			EntryPoints = ["/docker-entrypoint.sh"],
			Volumes = ["/data"],
			Tags = ["1.27", "latest"],
			ImageSize = 76300000,
			ImageSizeWithUnits = "72.8 MB",
			VulnsCount = 12,
			BaseImage = "debian:12",
			PolicyStatus = "FAILED",
			Policy = "No criticals",
			PipelineName = "build",
			PipelineType = "github",
			ScanSource = "registry"
		});
	}

	[Fact]
	public async Task Count_PostsQuery()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Images.CountAsync(new SearchRequest(), ct), CountJson);
		call.ShouldBe(HttpMethod.Post, Prefix + "images/search/count", body: "{}");
	}

	[Fact]
	public async Task GetSourceTree_SendsGridAndReadsSources()
	{
		const string Response = """
			{"registries": [{"type": "HARBOR", "total_count": 5, "items": [{"url": "registry.example.com", "count": 5}]}],
			 "pipelines": [{"type": "github", "total_count": 2, "items": [{"name": "build", "count": 2}]}],
			 "clusters": [{"type": "k8s", "total_count": 1, "items": [{"cluster_name": "prod", "count": 1}]}]}
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Images.GetSourceTreeAsync(SourceTreeGrid.Vulnerabilities, ct), Response);
		call.ShouldBe(HttpMethod.Get, Prefix + "source-tree", "?grid=vulns");

		var tree = await ReadWhenReadOnlyAsync<TenableEnclaveClient, SourceTree>((c, ct) => c.Images.GetSourceTreeAsync(SourceTreeGrid.Images, ct), Response);
		tree.Should().BeEquivalentTo(new SourceTree
		{
			Registries = [new SourceTreeGroup { Type = "HARBOR", TotalCount = 5, Items = [new SourceTreeItem { Url = "registry.example.com", Count = 5 }] }],
			Pipelines = [new SourceTreeGroup { Type = "github", TotalCount = 2, Items = [new SourceTreeItem { Name = "build", Count = 2 }] }],
			Clusters = [new SourceTreeGroup { Type = "k8s", TotalCount = 1, Items = [new SourceTreeItem { ClusterName = "prod", Count = 1 }] }]
		});
	}

	[Theory]
	[InlineData(SourceTreeGrid.Images, "images")]
	[InlineData(SourceTreeGrid.Packages, "packages")]
	[InlineData(SourceTreeGrid.Layers, "layers")]
	public async Task GetSourceTree_SendsEachGrid(SourceTreeGrid grid, string wire)
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Images.GetSourceTreeAsync(grid, ct), "{}");
		call.Uri.Query.Should().Be("?grid=" + wire);
	}

	[Fact]
	public async Task ListTags_ReadsTags()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Images.ListTagsAsync(ct), """{"tags": ["latest"]}""");
		call.ShouldBe(HttpMethod.Get, Prefix + "images/tags");

		var tags = await TestClient.ReadAsync<TenableEnclaveClient, ImageTags>((c, ct) => c.Images.ListTagsAsync(ct), """{"tags": ["latest", "1.27"]}""");
		tags.Tags.Should().Equal("latest", "1.27");
	}

	[Fact]
	public async Task Delete_PostsAssetIdsAndIsRefusedWhenReadOnly()
	{
		var request = new ImageDeleteRequest { AssetIds = [Guid.Parse("8f14e45f-ceea-467a-9575-4f1b3d6e5a10")] };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Images.DeleteAsync(request, ct), """{"message": "Deletion accepted"}""");
		call.ShouldBe(HttpMethod.Post, Prefix + "images/delete", body: """{"asset_ids":["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"]}""");

		var result = await TestClient.ReadAsync<TenableEnclaveClient, MessageResult>((c, ct) => c.Images.DeleteAsync(request, ct), """{"message": "Deletion accepted"}""");
		result.Message.Should().Be("Deletion accepted");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Images.DeleteAsync(request, ct), "POST", Prefix + "images/delete");
	}

	[Fact]
	public async Task DownloadSbom_PostsRequestAndReturnsFile()
	{
		var request = new SbomRequest { Name = "nginx", CycloneDxVersion = "1.5", CycloneDxFormat = SbomFormat.Xml, AssetIds = [Guid.Parse("8f14e45f-ceea-467a-9575-4f1b3d6e5a10")] };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>(async (c, ct) => (await c.Images.DownloadSbomAsync(request, ct)).Dispose(), "{}");
		call.ShouldBe(HttpMethod.Post, Prefix + "exports/sbom", body: """{"name":"nginx","cyclone_dx_version":"1.5","cyclone_dx_format":"xml","asset_ids":["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"]}""");

		var stub = new StubHandler();
		stub.EnqueueFile(Encoding.UTF8.GetBytes("""{"bomFormat":"CycloneDX"}"""), "application/octet-stream", "sbom.json");
		using var client = TestClient.Create<TenableEnclaveClient>(stub, o => o.IsReadOnly = true);
		using var content = await client.Images.DownloadSbomAsync(new SbomRequest { CycloneDxFormat = SbomFormat.Json }, TestContext.Current.CancellationToken);
		(await content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("""{"bomFormat":"CycloneDX"}""");
		stub.Calls.Should().ContainSingle().Which.Body.Should().Be("""{"cyclone_dx_format":"json"}""", "a read-only client sends an SBOM download");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Images.ListTagsAsync(ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Forbidden", "message": "Missing permConSecViewApp"}""",
			"Missing permConSecViewApp");

	private static DateTimeOffset Day(int dayOfMonth) => new(2026, 10, dayOfMonth, 0, 0, 0, TimeSpan.Zero);
}
