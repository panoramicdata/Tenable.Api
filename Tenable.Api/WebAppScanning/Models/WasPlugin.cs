using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The details of a Web App Scanning plugin.</summary>
public sealed class WasPlugin : WasPluginSummary
{
	/// <summary>A description of the vulnerability (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>A summary of the vulnerability (<c>synopsis</c>).</summary>
	[JsonPropertyName("synopsis")]
	public string? Synopsis { get; init; }

	/// <summary>How to remediate the vulnerability (<c>solution</c>).</summary>
	[JsonPropertyName("solution")]
	public string? Solution { get; init; }

	/// <summary>The risk factor, from <c>info</c> to <c>critical</c> (<c>risk_factor</c>).</summary>
	[JsonPropertyName("risk_factor")]
	public string? RiskFactor { get; init; }

	/// <summary>When the plugin was published, as Tenable writes it (<c>published</c>).</summary>
	[JsonPropertyName("published")]
	public string? Published { get; init; }

	/// <summary>When Tenable last modified the plugin, as Tenable writes it (<c>plugin_modified</c>).</summary>
	[JsonPropertyName("plugin_modified")]
	public string? PluginModified { get; init; }

	/// <summary>When Tenable published the plugin (<c>plugin_published</c>).</summary>
	[JsonPropertyName("plugin_published")]
	public DateTimeOffset? PluginPublished { get; init; }

	/// <summary>When a patch was published (<c>patch_published</c>).</summary>
	[JsonPropertyName("patch_published")]
	public DateTimeOffset? PatchPublished { get; init; }

	/// <summary>When the vulnerability was disclosed (<c>vuln_published</c>).</summary>
	[JsonPropertyName("vuln_published")]
	public DateTimeOffset? VulnPublished { get; init; }

	/// <summary>When the plugin record was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the plugin record was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>Whether the plugin is deprecated (<c>is_deprecated</c>).</summary>
	[JsonPropertyName("is_deprecated")]
	public bool? IsDeprecated { get; init; }

	/// <summary>Whether a public exploit exists (<c>exploit_available</c>).</summary>
	[JsonPropertyName("exploit_available")]
	public bool? ExploitAvailable { get; init; }

	/// <summary>How quickly the vulnerability can be remediated (<c>remediable</c>).</summary>
	[JsonPropertyName("remediable")]
	public string? Remediable { get; init; }

	/// <summary>References about the vulnerability (<c>see_also</c>).</summary>
	[JsonPropertyName("see_also")]
	public IReadOnlyList<string> SeeAlso { get; init; } = [];

	/// <summary>The CVSSv2 base score (<c>cvss_base_score</c>).</summary>
	[JsonPropertyName("cvss_base_score")]
	public double? CvssBaseScore { get; init; }

	/// <summary>The CVSSv2 vector (<c>cvss_vector</c>).</summary>
	[JsonPropertyName("cvss_vector")]
	public string? CvssVector { get; init; }

	/// <summary>The CVSSv3 base score (<c>cvss3_base_score</c>).</summary>
	[JsonPropertyName("cvss3_base_score")]
	public double? Cvss3BaseScore { get; init; }

	/// <summary>The CVSSv3 vector (<c>cvss3_vector</c>).</summary>
	[JsonPropertyName("cvss3_vector")]
	public string? Cvss3Vector { get; init; }

	/// <summary>The CVSSv4 base score (<c>cvss4_base_score</c>).</summary>
	[JsonPropertyName("cvss4_base_score")]
	public double? Cvss4BaseScore { get; init; }

	/// <summary>The CVSSv4 vector (<c>cvss4_vector</c>).</summary>
	[JsonPropertyName("cvss4_vector")]
	public string? Cvss4Vector { get; init; }

	/// <summary>The CVE the scores derive from (<c>cvss_score_source</c>).</summary>
	[JsonPropertyName("cvss_score_source")]
	public string? CvssScoreSource { get; init; }

	/// <summary>The CPE of the software the plugin targets (<c>cpe</c>).</summary>
	[JsonPropertyName("cpe")]
	public string? Cpe { get; init; }

	/// <summary>The CVEs (<c>cves</c>).</summary>
	[JsonPropertyName("cves")]
	public IReadOnlyList<string> Cves { get; init; } = [];

	/// <summary>The CWE IDs (<c>cwe</c>).</summary>
	[JsonPropertyName("cwe")]
	public IReadOnlyList<string> Cwe { get; init; } = [];

	/// <summary>The WASC categories (<c>wasc</c>).</summary>
	[JsonPropertyName("wasc")]
	public IReadOnlyList<string> Wasc { get; init; } = [];

	/// <summary>The CAPEC IDs (<c>capec</c>).</summary>
	[JsonPropertyName("capec")]
	public IReadOnlyList<string> Capec { get; init; } = [];

	/// <summary>The Bugtraq IDs (<c>bids</c>).</summary>
	[JsonPropertyName("bids")]
	public IReadOnlyList<string> Bids { get; init; } = [];

	/// <summary>The OWASP categories (<c>owasp</c>).</summary>
	[JsonPropertyName("owasp")]
	public IReadOnlyList<WasOwaspCategory> Owasp { get; init; } = [];

	/// <summary>The OWASP ASVS requirements (<c>owasp_asvs</c>).</summary>
	[JsonPropertyName("owasp_asvs")]
	public IReadOnlyList<string> OwaspAsvs { get; init; } = [];

	/// <summary>The DISA STIG requirements (<c>disa_stig</c>).</summary>
	[JsonPropertyName("disa_stig")]
	public IReadOnlyList<string> DisaStig { get; init; } = [];

	/// <summary>The HIPAA requirements (<c>hipaa</c>).</summary>
	[JsonPropertyName("hipaa")]
	public IReadOnlyList<string> Hipaa { get; init; } = [];

	/// <summary>The ISO requirements (<c>iso</c>).</summary>
	[JsonPropertyName("iso")]
	public IReadOnlyList<string> Iso { get; init; } = [];

	/// <summary>The NIST SP 800-53 controls (<c>nist</c>).</summary>
	[JsonPropertyName("nist")]
	public IReadOnlyList<string> Nist { get; init; } = [];

	/// <summary>The PCI DSS requirements (<c>pci_dss</c>).</summary>
	[JsonPropertyName("pci_dss")]
	public IReadOnlyList<string> PciDss { get; init; } = [];
}
