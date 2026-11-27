using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields of the Container Security asset age-out settings that are both read and written.</summary>
public abstract class AssetAgeOutSettingsBase
{
	/// <summary>Whether old assets are removed (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The age, in days, past which an asset is removed (<c>expire_assets_older_than_in_days</c>).</summary>
	[JsonPropertyName("expire_assets_older_than_in_days")]
	public int? ExpireAssetsOlderThanInDays { get; init; }

	/// <summary>The asset date the age is measured from (<c>expires_assets_on_field</c>).</summary>
	[JsonPropertyName("expires_assets_on_field")]
	public string? ExpiresAssetsOnField { get; init; }

	/// <summary>When the age-out runs (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public Schedule? Schedule { get; init; }
}
