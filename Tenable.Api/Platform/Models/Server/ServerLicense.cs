using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Licensing;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The licence of a Tenable Vulnerability Management container.</summary>
public sealed class ServerLicense : LicenseBase
{
	/// <summary>Whether the classic user interface is hidden (<c>hide_classic_ui</c>).</summary>
	[JsonPropertyName("hide_classic_ui")]
	public bool? HideClassicUi { get; init; }

	/// <summary>The Tenable One licensing mode (<c>tenable_one_mode</c>), such as <c>enterprise</c>.</summary>
	[JsonPropertyName("tenable_one_mode")]
	public string? TenableOneMode { get; init; }

	/// <summary>How many bytes of export data the container may store (<c>export_storage_quota</c>).</summary>
	[JsonPropertyName("export_storage_quota")]
	public long? ExportStorageQuota { get; init; }

	/// <summary>The most days an export may be kept (<c>export_max_expiration_delay</c>).</summary>
	[JsonPropertyName("export_max_expiration_delay")]
	public int? ExportMaxExpirationDelay { get; init; }

	/// <summary>The licensing state of each Tenable application, by application code such as <c>was</c> (<c>apps</c>).</summary>
	[JsonPropertyName("apps")]
	public IReadOnlyDictionary<string, ServerLicensedApp> Apps { get; init; } = new Dictionary<string, ServerLicensedApp>();
}
