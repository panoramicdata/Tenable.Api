using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

public class WasPluginsTests
{
	[Fact]
	public async Task List_SendsPagingAndReadsPlugins()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Plugins.ListAsync(Paging, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/plugins", PagingQuery);

		var page = await TestClient.ReadAsync<TenableCloudClient, WasPage<WasPluginSummary>>(
			(c, ct) => c.WebAppScanning.Plugins.ListAsync(null, ct),
			"""{"items": [{"plugin_id": 98000, "name": "SQL Injection", "family": "Injection", "policy": ["api"]}]}""");
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new WasPluginSummary { PluginId = 98000, Name = "SQL Injection", Family = "Injection", Policy = ["api"] });
	}

	[Fact]
	public async Task Get_ReadsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Plugins.GetAsync(98000, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/plugins/98000");

		const string json = """
			{"plugin_id": 98000, "name": "SQL Injection", "family": "Injection", "policy": ["api"], "description": "Injection", "synopsis": "SQLi",
			"solution": "Use parameters", "risk_factor": "high", "published": "2019-01-01", "plugin_modified": "2026-01-01",
			"plugin_published": "2019-01-01T00:00:00Z", "patch_published": "2019-02-01T00:00:00Z", "vuln_published": "2018-12-01T00:00:00Z",
			"created_at": "2019-01-01T00:00:00Z", "updated_at": "2026-01-01T00:00:00Z", "is_deprecated": false, "exploit_available": true,
			"remediable": "easy", "see_also": ["https://owasp.org"], "cvss_base_score": 7.5, "cvss_vector": "CVSS2#AV:N", "cvss3_base_score": 9.8,
			"cvss3_vector": "CVSS:3.0/AV:N", "cvss4_base_score": 9.3, "cvss4_vector": "CVSS:4.0/AV:N", "cvss_score_source": "CVE-2019-0001",
			"cpe": "cpe:/a:example", "cves": ["CVE-2019-0001"], "cwe": ["89"], "wasc": ["19"], "capec": ["66"], "bids": ["1"],
			"owasp": [{"category": "A1", "year": "2021"}], "owasp_asvs": ["5.3.4"], "disa_stig": ["V-1"], "hipaa": ["164.306"], "iso": ["27001"],
			"nist": ["SI-10"], "pci_dss": ["6.5.1"]}
			""";
		var plugin = await TestClient.ReadAsync<TenableCloudClient, WasPlugin>((c, ct) => c.WebAppScanning.Plugins.GetAsync(98000, ct), json);
		plugin.Should().BeEquivalentTo(new WasPlugin
		{
			PluginId = 98000,
			Name = "SQL Injection",
			Family = "Injection",
			Policy = ["api"],
			Description = "Injection",
			Synopsis = "SQLi",
			Solution = "Use parameters",
			RiskFactor = "high",
			Published = "2019-01-01",
			PluginModified = "2026-01-01",
			PluginPublished = Utc(2019, 1, 1),
			PatchPublished = Utc(2019, 2, 1),
			VulnPublished = Utc(2018, 12, 1),
			CreatedAt = Utc(2019, 1, 1),
			UpdatedAt = Utc(2026, 1, 1),
			IsDeprecated = false,
			ExploitAvailable = true,
			Remediable = "easy",
			SeeAlso = ["https://owasp.org"],
			CvssBaseScore = 7.5,
			CvssVector = "CVSS2#AV:N",
			Cvss3BaseScore = 9.8,
			Cvss3Vector = "CVSS:3.0/AV:N",
			Cvss4BaseScore = 9.3,
			Cvss4Vector = "CVSS:4.0/AV:N",
			CvssScoreSource = "CVE-2019-0001",
			Cpe = "cpe:/a:example",
			Cves = ["CVE-2019-0001"],
			Cwe = ["89"],
			Wasc = ["19"],
			Capec = ["66"],
			Bids = ["1"],
			Owasp = [new WasOwaspCategory { Category = "A1", Year = "2021" }],
			OwaspAsvs = ["5.3.4"],
			DisaStig = ["V-1"],
			Hipaa = ["164.306"],
			Iso = ["27001"],
			Nist = ["SI-10"],
			PciDss = ["6.5.1"]
		});
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Plugins.GetAsync(1, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Plugin not found"}""",
			"Plugin not found");

	private static DateTimeOffset Utc(int year, int month, int day) => new(year, month, day, 0, 0, 0, TimeSpan.Zero);
}
