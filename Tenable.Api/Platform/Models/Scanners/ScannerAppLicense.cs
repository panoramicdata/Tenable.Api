using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>One Tenable product in a scanner's licence.</summary>
public sealed class ScannerAppLicense
{
	/// <summary>The licence type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The licensing mode (<c>mode</c>), such as <c>standard</c>.</summary>
	[JsonPropertyName("mode")]
	public string? Mode { get; init; }

	/// <summary>When it expires (<c>expiration_date</c>).</summary>
	[JsonPropertyName("expiration_date")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>The activation code (<c>activation_code</c>). Treat it as a secret.</summary>
	[JsonPropertyName("activation_code")]
	public string? ActivationCode { get; init; }

	/// <summary>The licensed gigabytes, for Container Security (<c>max_gb</c>).</summary>
	[JsonPropertyName("max_gb")]
	public int? MaxGb { get; init; }

	/// <summary>The licensed web assets, for Web App Scanning (<c>web_assets</c>).</summary>
	[JsonPropertyName("web_assets")]
	public int? WebAssets { get; init; }
}
