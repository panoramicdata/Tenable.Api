using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The licensing state of one Tenable application.</summary>
public sealed class ServerLicensedApp
{
	/// <summary>The application's name in the user interface (<c>display_name</c>).</summary>
	[JsonPropertyName("display_name")]
	public string? DisplayName { get; init; }

	/// <summary>Whether the application is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>Whether the application's licence has expired (<c>expired</c>).</summary>
	[JsonPropertyName("expired")]
	public bool? Expired { get; init; }

	/// <summary>When the application's licence expires (<c>expiration_date</c>, epoch seconds).</summary>
	[JsonPropertyName("expiration_date")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>The application's relative path in the user interface (<c>link</c>).</summary>
	[JsonPropertyName("link")]
	public string? Link { get; init; }

	/// <summary>The application's position in the user interface list (<c>ordinal</c>).</summary>
	[JsonPropertyName("ordinal")]
	public int? Ordinal { get; init; }

	/// <summary>The licensing mode (<c>mode</c>), such as <c>standard</c>, <c>eval</c>, <c>basic</c> or <c>enterprise</c>.</summary>
	[JsonPropertyName("mode")]
	public string? Mode { get; init; }

	/// <summary>How many assets are licensed (<c>assets</c>); -1 for no limit.</summary>
	[JsonPropertyName("assets")]
	public int? Assets { get; init; }

	/// <summary>How many agents are licensed (<c>agents</c>); -1 for no limit.</summary>
	[JsonPropertyName("agents")]
	public int? Agents { get; init; }

	/// <summary>How many users are licensed (<c>users</c>).</summary>
	[JsonPropertyName("users")]
	public int? Users { get; init; }

	/// <summary>The asset-weighting ratio applied when counting assets (<c>ratio</c>).</summary>
	[JsonPropertyName("ratio")]
	public double? Ratio { get; init; }

	/// <summary>How many resources are licensed (<c>resources</c>).</summary>
	[JsonPropertyName("resources")]
	public int? Resources { get; init; }

	/// <summary>The most assets the application may hold (<c>asset_limit</c>).</summary>
	[JsonPropertyName("asset_limit")]
	public int? AssetLimit { get; init; }

	/// <summary>The most concurrently active users (<c>max_active_user</c>).</summary>
	[JsonPropertyName("max_active_user")]
	public int? MaxActiveUser { get; init; }

	/// <summary>The most scans the application may run at once (<c>concurrent_scan_limit</c>).</summary>
	[JsonPropertyName("concurrent_scan_limit")]
	public int? ConcurrentScanLimit { get; init; }

	/// <summary>How many web assets are licensed (<c>web_assets</c>).</summary>
	[JsonPropertyName("web_assets")]
	public int? WebAssets { get; init; }

	/// <summary>The user interface mode (<c>ui_mode</c>), such as <c>NEW</c>.</summary>
	[JsonPropertyName("ui_mode")]
	public string? UiMode { get; init; }

	/// <summary>The activation code (<c>activation_code</c>).</summary>
	[JsonPropertyName("activation_code")]
	public string? ActivationCode { get; init; }

	/// <summary>The licensed major version (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public int? Version { get; init; }

	/// <summary>Whether the application is licensed under an evaluation (<c>evaluation</c>).</summary>
	[JsonPropertyName("evaluation")]
	public bool? Evaluation { get; init; }

	/// <summary>How often the application refreshes its data (<c>refresh_frequency</c>), such as <c>2weeks</c>.</summary>
	[JsonPropertyName("refresh_frequency")]
	public string? RefreshFrequency { get; init; }

	/// <summary>The monthly quota of weighted tokens (<c>monthly_weighted_token_quota</c>).</summary>
	[JsonPropertyName("monthly_weighted_token_quota")]
	public long? MonthlyWeightedTokenQuota { get; init; }

	/// <summary>When the Vulnerability Management part of the licence expires (<c>vm_expiration_date</c>, epoch seconds).</summary>
	[JsonPropertyName("vm_expiration_date")]
	public DateTimeOffset? VmExpirationDate { get; init; }

	/// <summary>When the agent part of the licence expires (<c>agents_expiration_date</c>, epoch seconds).</summary>
	[JsonPropertyName("agents_expiration_date")]
	public DateTimeOffset? AgentsExpirationDate { get; init; }
}
