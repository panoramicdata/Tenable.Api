using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

public class WasFiltersTests
{
	private const string FiltersJson = """
		{"filters": [{"name": "status", "readable_name": "Status", "operators": ["eq", "neq"],
		"control": {"type": "dropdown", "regex": null, "readable_regex": "TEXT", "max_length": 20, "list": ["completed", "running"]}}]}
		""";

	private static readonly WasFilterList ExpectedFilters = new()
	{
		Filters =
		[
			new WasFilterDefinition
			{
				Name = "status",
				ReadableName = "Status",
				Operators = ["eq", "neq"],
				Control = new WasFilterControl { Type = "dropdown", ReadableRegex = "TEXT", MaxLength = 20, Values = ["completed", "running"] }
			}
		]
	};

	[Fact]
	public async Task ListConfigFilters_ReadsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Filters.ListConfigFiltersAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/configs/filters");

		var filters = await TestClient.ReadAsync<TenableCloudClient, WasFilterList>((c, ct) => c.WebAppScanning.Filters.ListConfigFiltersAsync(ct), FiltersJson);
		filters.Should().BeEquivalentTo(ExpectedFilters);
	}

	[Fact]
	public async Task ListScanFilters_GetsFiltersOfConfiguration()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Filters.ListScanFiltersAsync(ConfigId, ct), FiltersJson);
		call.ShouldBe(HttpMethod.Get, "/was/v2/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e/scans/filters");
	}

	[Fact]
	public async Task ListUserTemplateFilters_GetsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Filters.ListUserTemplateFiltersAsync(ct), FiltersJson);
		call.ShouldBe(HttpMethod.Get, "/was/v2/user-templates/filters");
	}

	[Fact]
	public async Task ListVulnerabilityFilters_GetsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Filters.ListVulnerabilityFiltersAsync(ct), FiltersJson);
		call.ShouldBe(HttpMethod.Get, "/was/v2/vulnerabilities/filters");
	}

	[Fact]
	public async Task ListScanVulnerabilityFilters_GetsFiltersOfScan()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Filters.ListScanVulnerabilityFiltersAsync(ScanId, ct), FiltersJson);
		call.ShouldBe(HttpMethod.Get, "/was/v2/scans/d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e/vulnerabilities/filters");
	}

	[Fact]
	public Task FiltersForbidden_RaiseApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Filters.ListVulnerabilityFiltersAsync(ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Forbidden"}""",
			"Forbidden");
}
