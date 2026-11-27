using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclavePackagesTests
{
	private const string PackageJson = """
		{"package_id": "5a6b7c8d-0000-4000-8000-000000000002", "name": "openssl", "version": "3.0.11", "type": "deb",
		 "last_seen": "2026-11-01T00:00:00Z", "vulns": {"CRITICAL": 0, "HIGH": 1, "MEDIUM": 0, "LOW": 0, "INFO": 0},
		 "layer_ids": ["1c2d3e4f-0000-4000-8000-000000000001"], "asset_ids": ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"], "images_count": 7,
		 "registry_urls": ["registry.example.com"], "pipeline_types": ["github"], "pipeline_names": ["build"],
		 "fix_versions": [{"name": "openssl", "version": "3.0.11", "fixed_version": "3.0.13", "cves": "CVE-2024-0727"}],
		 "vulns_count": 1, "scan_sources": ["registry"], "registry_types": ["HARBOR"]}
		""";

	[Fact]
	public async Task Search_PostsQueryAndReadsPackages()
	{
		var page = await ShouldSearchEnclaveGridAsync<ContainerPackage>("packages", (c, r, ct) => c.Packages.SearchAsync(r, ct), (c, r, ct) => c.Packages.CountAsync(r, ct), PackageJson);

		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new ContainerPackage
		{
			PackageId = "5a6b7c8d-0000-4000-8000-000000000002",
			Name = "openssl",
			Version = "3.0.11",
			Type = "deb",
			LastSeen = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			Vulns = new SeverityCounts { Critical = 0, High = 1, Medium = 0, Low = 0, Info = 0 },
			LayerIds = ["1c2d3e4f-0000-4000-8000-000000000001"],
			AssetIds = ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"],
			ImagesCount = 7,
			RegistryUrls = ["registry.example.com"],
			PipelineTypes = ["github"],
			PipelineNames = ["build"],
			FixVersions = [new PackageFixVersion { Name = "openssl", Version = "3.0.11", FixedVersion = "3.0.13", Cves = "CVE-2024-0727" }],
			VulnsCount = 1,
			ScanSources = ["registry"],
			RegistryTypes = ["HARBOR"]
		});
	}

	[Fact]
	public Task ServerError_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Packages.CountAsync(new SearchRequest(), ct),
			HttpStatusCode.InternalServerError,
			"""{"message": "Search failed"}""",
			"Search failed");
}
