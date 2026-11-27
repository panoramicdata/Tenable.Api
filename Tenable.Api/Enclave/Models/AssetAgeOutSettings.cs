using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The Container Security asset age-out settings, which remove assets not seen for a while.</summary>
public sealed class AssetAgeOutSettings : AssetAgeOutSettingsBase
{
	/// <summary>When the settings were created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the settings were last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
