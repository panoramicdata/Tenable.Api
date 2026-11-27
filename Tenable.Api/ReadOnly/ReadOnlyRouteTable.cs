namespace Tenable.Api.ReadOnly;

/// <summary>
/// Every API's exceptions to the read-only rule (see <see cref="ReadOnlyRoutes"/> for the template syntax). Add a POST
/// here only when it changes nothing (a search, a count, a list with a filter body, an export request), and a GET when
/// it acts or may act (sends a message, regenerates or issues a credential).
/// </summary>
internal static class ReadOnlyRouteTable
{
	/// <summary>Attack Surface Management.</summary>
	public static ReadOnlyRoutes Asm { get; } = new(
		[
			"assets", "assets/export/csv", "assets/export/json", "assets/export/xlsx", "dashboard", "export/download",
			"hiddenassets", "inventory", "source/{#}", "sources/export/csv", "sources/export/xlsx", "suggestions/count",
			"suggestions/list", "tags/search", "txt-records/search", "user-action-logs"
		],
		[]);

	/// <summary>Vulnerability Management.</summary>
	public static ReadOnlyRoutes VulnerabilityManagement { get; } = new(
		[
			"reports/export", "scans/{scan_id}/export", "scans/check-auto-targets", "vulns/export", "assets/export",
			"assets/v2/export", "compliance/export", "plugins/families/_byName", "remediation/search", "remediation/goal/search",
			"shared-collections/_byName"
		],
		[]);

	/// <summary>Platform and Settings.</summary>
	public static ReadOnlyRoutes Platform { get; } = new(
		["v1/recast/rules/search", "settings/connectors/aws/cloudtrails"],
		["settings/connectors/azure-fa/{connector_id}/arm-template"]);

	/// <summary>Web App Scanning.</summary>
	public static ReadOnlyRoutes WebAppScanning { get; } = new(
		[
			"was/v2/configs/search", "was/v2/configs/{config_id}/scans/search", "was/v2/scans/{scan_id}/vulnerabilities/search",
			"was/v2/user-templates/search", "was/v2/vulnerabilities/search", "was/v1/export/vulns"
		],
		[]);

	/// <summary>MSSP.</summary>
	public static ReadOnlyRoutes Mssp { get; } = new([], []);

	/// <summary>Exposure Management.</summary>
	public static ReadOnlyRoutes ExposureManagement { get; } = new(
		[
			"api/v1/t1/apa/top-attack-paths/search", "api/v1/t1/apa/top-attack-techniques/search", "api/v1/export/attack-path",
			"api/v1/export/attack-technique", "api/v1/export/mitre-heatmap", "api/v1/t1/inventory/assets/search",
			"api/v1/t1/inventory/findings/search", "api/v1/t1/inventory/software/search", "api/v1/t1/inventory/export/assets",
			"api/v1/t1/inventory/export/findings", "api/v1/t1/tags/search"
		],
		[]);

	/// <summary>PCI ASV.</summary>
	public static ReadOnlyRoutes PciAsv { get; } = new([], []);

	/// <summary>Identity Exposure.</summary>
	public static ReadOnlyRoutes IdentityExposure { get; } = new(
		[
			"api/profiles/{profileId}/checkers/{checkerId}/ad-objects/search",
			"api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances",
			"api/profiles/{profileId}/checkers/{checkerId}/deviances",
			"api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/deviances",
			"api/events/search"
		],
		["api/saml-configuration/generate-certificate", "api/syslogs/test-message/{id}", "api/email-notifiers/test-message/{id}"]);

	/// <summary>Enclave Container Security and the Enclave platform.</summary>
	public static ReadOnlyRoutes Enclave { get; } = new(
		[
			"public/consec/api/v1/images/search", "public/consec/api/v1/images/search/count",
			"public/consec/api/v1/layers/search", "public/consec/api/v1/layers/search/count",
			"public/consec/api/v1/packages/search", "public/consec/api/v1/packages/search/count",
			"public/consec/api/v1/vulns/search", "public/consec/api/v1/vulns/search/count",
			"public/consec/api/v1/scans/search", "public/consec/api/v1/scanners/search",
			"public/consec/api/v1/exports/images/layers", "public/consec/api/v1/exports/images/packages",
			"public/consec/api/v1/exports/images/vulns", "public/consec/api/v1/exports/vulns/images",
			"public/consec/api/v1/exports/vulns/layers", "public/consec/api/v1/exports/vulns/packages",
			"public/consec/api/v1/exports/sbom"
		],
		["public/consec/api/v1/scanners/{scanner_id}/download"]);

	/// <summary>The cloud.tenable.com products, which share one client.</summary>
	public static IReadOnlyList<ReadOnlyRoutes> Cloud { get; } =
		[VulnerabilityManagement, Platform, WebAppScanning, Mssp, ExposureManagement, PciAsv];
}
