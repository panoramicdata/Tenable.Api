using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveVulnerabilitiesTests
{
	private const string VulnerabilityJson = """
		{"plugin_id": 187654, "script_name": "Debian DSA-5600-1 : openssl", "script_family": "Debian Local Security Checks",
		 "synopsis": "The remote host is missing a security update.", "solution": "Upgrade openssl.", "see_also": "https://www.debian.org/security/",
		 "cpe": "cpe:/o:debian:debian_linux:12", "cves": ["CVE-2024-0727"], "vendor_severity": "High", "exploit_available": true,
		 "exploitability_ease": "Exploits are available", "risk_factor": "High", "references_map": {"DSA": ["5600-1"]},
		 "patch_publication_date": "2026-01-10", "plugin_modification_date": "2026-01-12", "plugin_publication_date": "2026-01-11",
		 "vuln_publication_date": "2026-01-09", "cvss_base_score": 5.0, "cvss_vector": "AV:N/AC:L/Au:N/C:N/I:N/A:P",
		 "cvss_temporal_vector": "E:U/RL:OF/RC:C", "cvss_temporal_score": 3.7, "cvss3_base_score": 5.5,
		 "cvss3_vector": "CVSS:3.0/AV:L/AC:L/PR:N/UI:R/S:U/C:N/I:N/A:H", "cvss3_temporal_vector": "E:U/RL:O/RC:C", "cvss3_temporal_score": 4.8,
		 "vpr_age_of_vuln": "0_7_days", "vpr_cvssv3_impact_score": 3.6, "vpr_exploit_code_maturity": "UNPROVEN", "vpr_generated_at": "2026-01-13",
		 "vpr_predicted_impact_score": false, "vpr_product_coverage": "LOW", "vpr_threat_intensity_last_28_days": "VERY_LOW",
		 "vpr_threat_model_type": "standard", "vpr_threat_model_version": "v2", "vpr_threat_recency": "NO_RECORDED_EVENTS",
		 "vpr_threat_sources_last_28": "NO_RECORDED_EVENTS", "vpr_tvs": 4.4, "vpr_vulnerability_id": "VPR-1", "epss": 0.02,
		 "epss_latest_score_date": "2026-01-14", "epss_model_version": "v4", "epss_percentile": 0.55, "images_count": 9,
		 "registry_urls": ["registry.example.com"], "asset_ids": ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"], "last_seen": "2026-11-01T00:00:00Z",
		 "cisa_kev": "false", "iavm": "2026-A-0001", "vulnerability_age": 30, "xref_name": "DSA", "scan_sources": ["registry"],
		 "registry_types": ["HARBOR"], "pipeline_types": [], "pipeline_names": null}
		""";

	[Fact]
	public async Task Search_PostsQueryAndReadsVulnerabilities()
	{
		var page = await ShouldSearchEnclaveGridAsync<ContainerVulnerability>("vulns", (c, r, ct) => c.Vulnerabilities.SearchAsync(r, ct), (c, r, ct) => c.Vulnerabilities.CountAsync(r, ct), VulnerabilityJson);

		var vulnerability = page.Items.Should().ContainSingle().Subject;
		vulnerability.ReferencesMap!.Value.GetProperty("DSA")[0].GetString().Should().Be("5600-1");
		vulnerability.Should().BeEquivalentTo(
			new ContainerVulnerability
			{
				PluginId = 187654,
				ScriptName = "Debian DSA-5600-1 : openssl",
				ScriptFamily = "Debian Local Security Checks",
				Synopsis = "The remote host is missing a security update.",
				Solution = "Upgrade openssl.",
				SeeAlso = "https://www.debian.org/security/",
				Cpe = "cpe:/o:debian:debian_linux:12",
				Cves = ["CVE-2024-0727"],
				VendorSeverity = "High",
				ExploitAvailable = true,
				ExploitabilityEase = "Exploits are available",
				RiskFactor = "High",
				PatchPublicationDate = "2026-01-10",
				PluginModificationDate = "2026-01-12",
				PluginPublicationDate = "2026-01-11",
				VulnPublicationDate = "2026-01-09",
				CvssBaseScore = 5.0,
				CvssVector = "AV:N/AC:L/Au:N/C:N/I:N/A:P",
				CvssTemporalVector = "E:U/RL:OF/RC:C",
				CvssTemporalScore = 3.7,
				Cvss3BaseScore = 5.5,
				Cvss3Vector = "CVSS:3.0/AV:L/AC:L/PR:N/UI:R/S:U/C:N/I:N/A:H",
				Cvss3TemporalVector = "E:U/RL:O/RC:C",
				Cvss3TemporalScore = 4.8,
				VprAgeOfVuln = "0_7_days",
				VprCvssv3ImpactScore = 3.6,
				VprExploitCodeMaturity = "UNPROVEN",
				VprGeneratedAt = "2026-01-13",
				VprPredictedImpactScore = false,
				VprProductCoverage = "LOW",
				VprThreatIntensityLast28Days = "VERY_LOW",
				VprThreatModelType = "standard",
				VprThreatModelVersion = "v2",
				VprThreatRecency = "NO_RECORDED_EVENTS",
				VprThreatSourcesLast28 = "NO_RECORDED_EVENTS",
				VprTvs = 4.4,
				VprVulnerabilityId = "VPR-1",
				Epss = 0.02,
				EpssLatestScoreDate = "2026-01-14",
				EpssModelVersion = "v4",
				EpssPercentile = 0.55,
				ImagesCount = 9,
				RegistryUrls = ["registry.example.com"],
				AssetIds = ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"],
				LastSeen = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
				CisaKev = "false",
				Iavm = "2026-A-0001",
				VulnerabilityAge = 30,
				XrefName = "DSA",
				ScanSources = ["registry"],
				RegistryTypes = ["HARBOR"],
				PipelineTypes = [],
				PipelineNames = []
			},
			o => o.Excluding(v => v.ReferencesMap));
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Vulnerabilities.SearchAsync(new SearchRequest(), ct),
			HttpStatusCode.Unauthorized,
			"""{"message": "Invalid API key"}""",
			"Invalid API key");
}
