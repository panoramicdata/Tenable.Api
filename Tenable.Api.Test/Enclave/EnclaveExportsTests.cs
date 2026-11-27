using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveExportsTests
{
	private const string AssetId = "8f14e45f-ceea-467a-9575-4f1b3d6e5a10";
	private const string PackageId = "5a6b7c8d-0000-4000-8000-000000000002";
	private const string LayerId = "1c2d3e4f-0000-4000-8000-000000000001";

	[Fact]
	public async Task ExportImageLayers_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "layer_id": "{{LayerId}}", "package_id": "{{PackageId}}", "version": "3.0.11", "package_name": "openssl",
			 "type": "deb", "info": "RUN apt-get install openssl", "layer_digest": "sha256:cc33", "layer_critical_vulns_count": 1,
			 "layer_high_vulns_count": 2, "layer_medium_vulns_count": 3, "layer_low_vulns_count": 4, "layer_total_vulns_count": 10,
			 "package_critical_vulns_count": 5, "package_high_vulns_count": 6, "package_medium_vulns_count": 7, "package_low_vulns_count": 8,
			 "package_total_vulns_count": 26}
			""";
		var rows = await ShouldExportEnclaveRowsAsync("images/layers", (c, r, ct) => c.Exports.ExportImageLayersAsync(r, ct), Row);

		rows.Should().ContainSingle().Which.Should().BeEquivalentTo(new ImageLayerExportItem
		{
			AssetId = AssetId,
			LayerId = LayerId,
			PackageId = PackageId,
			Version = "3.0.11",
			PackageName = "openssl",
			Type = "deb",
			Info = "RUN apt-get install openssl",
			LayerDigest = "sha256:cc33",
			LayerCriticalVulnsCount = 1,
			LayerHighVulnsCount = 2,
			LayerMediumVulnsCount = 3,
			LayerLowVulnsCount = 4,
			LayerTotalVulnsCount = 10,
			PackageCriticalVulnsCount = 5,
			PackageHighVulnsCount = 6,
			PackageMediumVulnsCount = 7,
			PackageLowVulnsCount = 8,
			PackageTotalVulnsCount = 26
		});
	}

	[Fact]
	public async Task ExportImagePackages_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "plugin_id": 187654, "script_name": "openssl update", "risk_factor": "High", "package_name": "openssl",
			 "type": "deb", "package_id": "{{PackageId}}", "version": "3.0.11", "cvss3_base_score": 7.5, "vpr_tvs": 6.1}
			""";
		var rows = await ShouldExportEnclaveRowsAsync("images/packages", (c, r, ct) => c.Exports.ExportImagePackagesAsync(r, ct), Row);

		rows.Should().ContainSingle().Which.Should().BeEquivalentTo(new ImagePackageExportItem
		{
			AssetId = AssetId,
			PluginId = 187654,
			ScriptName = "openssl update",
			RiskFactor = "High",
			PackageName = "openssl",
			Type = "deb",
			PackageId = PackageId,
			Version = "3.0.11",
			Cvss3BaseScore = 7.5,
			VprTvs = 6.1
		});
	}

	[Fact]
	public async Task ExportImageVulnerabilities_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "plugin_id": 187654, "package_id": "{{PackageId}}", "version": "3.0.11", "package_name": "openssl",
			 "type": "deb", "package_critical_vulns_count": 1, "package_high_vulns_count": 2, "package_medium_vulns_count": 3,
			 "package_low_vulns_count": 4, "package_total_vulns_count": 10, "script_name": "openssl update", "risk_factor": "High",
			 "cvss3_base_score": 7.5, "vpr_tvs": 6.1}
			""";
		var rows = await ShouldExportEnclaveRowsAsync("images/vulns", (c, r, ct) => c.Exports.ExportImageVulnerabilitiesAsync(r, ct), Row);

		rows.Should().ContainSingle().Which.Should().BeEquivalentTo(new ImageVulnerabilityExportItem
		{
			AssetId = AssetId,
			PluginId = 187654,
			PackageId = PackageId,
			Version = "3.0.11",
			PackageName = "openssl",
			Type = "deb",
			PackageCriticalVulnsCount = 1,
			PackageHighVulnsCount = 2,
			PackageMediumVulnsCount = 3,
			PackageLowVulnsCount = 4,
			PackageTotalVulnsCount = 10,
			ScriptName = "openssl update",
			RiskFactor = "High",
			Cvss3BaseScore = 7.5,
			VprTvs = 6.1
		});
	}

	[Fact]
	public async Task ExportVulnerabilityImages_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "image_name": "library/nginx", "plugin_finding_id": "{{LayerId}}", "plugin_id": 187654,
			 "last_updated": "2026-11-01T00:00:00Z", "base_image": true, "plugin_output": {"installed": "3.0.11"} }
			""";
		var rows = await ShouldExportEnclaveRowsAsync("vulns/images", (c, r, ct) => c.Exports.ExportVulnerabilityImagesAsync(r, ct), Row);

		var row = rows.Should().ContainSingle().Subject;
		row.PluginOutput!.Value.GetProperty("installed").GetString().Should().Be("3.0.11");
		row.Should().BeEquivalentTo(
			new VulnerabilityImageExportItem
			{
				AssetId = AssetId,
				ImageName = "library/nginx",
				PluginFindingId = LayerId,
				PluginId = 187654,
				LastUpdated = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
				BaseImage = true
			},
			o => o.Excluding(r => r.PluginOutput));
	}

	[Fact]
	public async Task ExportVulnerabilityLayers_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "plugin_id": 187654, "name": "library/nginx", "last_updated": "2026-11-01T00:00:00Z",
			 "layer_id": "{{LayerId}}", "layer_digest": "sha256:cc33", "image_critical_vulns_count": 1, "image_high_vulns_count": 2,
			 "image_medium_vulns_count": 3, "image_low_vulns_count": 4, "image_total_vulns_count": 10}
			""";
		var rows = await ShouldExportEnclaveRowsAsync("vulns/layers", (c, r, ct) => c.Exports.ExportVulnerabilityLayersAsync(r, ct), Row);

		rows.Should().ContainSingle().Which.Should().BeEquivalentTo(new VulnerabilityLayerExportItem
		{
			AssetId = AssetId,
			PluginId = 187654,
			Name = "library/nginx",
			LastUpdated = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			LayerId = LayerId,
			LayerDigest = "sha256:cc33",
			ImageCriticalVulnsCount = 1,
			ImageHighVulnsCount = 2,
			ImageMediumVulnsCount = 3,
			ImageLowVulnsCount = 4,
			ImageTotalVulnsCount = 10
		});
	}

	[Fact]
	public async Task ExportVulnerabilityPackages_PostsRequestAndReadsRows()
	{
		const string Row = $$"""
			{"asset_id": "{{AssetId}}", "plugin_id": 187654, "name": "library/nginx", "image_last_updated": "2026-11-01T00:00:00Z",
			 "package_last_updated": "2026-11-02T00:00:00Z", "package_id": "{{PackageId}}", "package_name": "openssl", "package_version": "3.0.11",
			 "package_type": "deb", "image_critical_vulns_count": 5, "image_high_vulns_count": 4, "image_medium_vulns_count": 3,
			 "image_low_vulns_count": 2, "image_total_vulns_count": 14}
			""";
		var rows = await ShouldExportEnclaveRowsAsync("vulns/packages", (c, r, ct) => c.Exports.ExportVulnerabilityPackagesAsync(r, ct), Row);

		rows.Should().ContainSingle().Which.Should().BeEquivalentTo(new VulnerabilityPackageExportItem
		{
			AssetId = AssetId,
			PluginId = 187654,
			Name = "library/nginx",
			ImageLastUpdated = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			PackageLastUpdated = new DateTimeOffset(2026, 11, 2, 0, 0, 0, TimeSpan.Zero),
			PackageId = PackageId,
			PackageName = "openssl",
			PackageVersion = "3.0.11",
			PackageType = "deb",
			ImageCriticalVulnsCount = 5,
			ImageHighVulnsCount = 4,
			ImageMediumVulnsCount = 3,
			ImageLowVulnsCount = 2,
			ImageTotalVulnsCount = 14
		});
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Exports.ExportImageLayersAsync(new ExportRequest(), ct),
			HttpStatusCode.Forbidden,
			"""{"message": "Missing permConSecExportData"}""",
			"Missing permConSecExportData");

	/// <summary>
	/// Asserts that <paramref name="export"/> posts <see cref="EnclaveContainerSecurityTestKit.ExportJson"/> to
	/// <c>exports/{path}</c>, that a read-only client sends it, and returns the rows read.
	/// </summary>
	private static async Task<IReadOnlyList<T>> ShouldExportEnclaveRowsAsync<T>(
		string path,
		Func<TenableEnclaveClient, ExportRequest, CancellationToken, Task<ExportResult<T>>> export,
		string rowJson)
	{
		var response = $$"""{"items": [{{rowJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => export(c, Export(), ct), response);
		call.ShouldBe(HttpMethod.Post, Prefix + "exports/" + path, body: ExportJson);

		var result = await ReadWhenReadOnlyAsync<TenableEnclaveClient, ExportResult<T>>((c, ct) => export(c, Export(), ct), response);
		return result.Items;
	}
}
