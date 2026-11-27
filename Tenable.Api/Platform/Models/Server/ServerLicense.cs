using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The licence of a Tenable Vulnerability Management container.</summary>
public sealed class ServerLicense
{
	/// <summary>The licence type code (<c>type</c>), such as <c>1</c> or <c>ep</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>How many IP addresses the licence covers (<c>ips</c>).</summary>
	[JsonPropertyName("ips")]
	public int? Ips { get; init; }

	/// <summary>How many agents the licence covers (<c>agents</c>).</summary>
	[JsonPropertyName("agents")]
	public int? Agents { get; init; }

	/// <summary>How many scanners the licence covers (<c>scanners</c>).</summary>
	[JsonPropertyName("scanners")]
	public int? Scanners { get; init; }

	/// <summary>How many users the licence covers (<c>users</c>).</summary>
	[JsonPropertyName("users")]
	public int? Users { get; init; }

	/// <summary>When the licence expires (<c>expiration_date</c>, epoch seconds).</summary>
	[JsonPropertyName("expiration_date")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>Whether the licence is an evaluation (<c>evaluation</c>).</summary>
	[JsonPropertyName("evaluation")]
	public bool? Evaluation { get; init; }

	/// <summary>Whether enterprise scanning is paused (<c>enterprise_pause</c>).</summary>
	[JsonPropertyName("enterprise_pause")]
	public bool? EnterprisePause { get; init; }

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

	/// <summary>How many licensed agents are in use (<c>agents_used</c>).</summary>
	[JsonPropertyName("agents_used")]
	public int? AgentsUsed { get; init; }

	/// <summary>How many licensed scanners are in use (<c>scanners_used</c>).</summary>
	[JsonPropertyName("scanners_used")]
	public int? ScannersUsed { get; init; }
}
