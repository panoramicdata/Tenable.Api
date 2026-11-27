using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A detection that contributed evidence for an attack technique.</summary>
public sealed class AttackTechniqueSource
{
	/// <summary>The ID of the detection, such as <c>nessus:71246</c> (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The kind of detection, such as <c>nessus plugin</c> or <c>CVE</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The UUID of the asset (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The provider, such as <c>NESSUS</c> (<c>provider_code</c>).</summary>
	[JsonPropertyName("provider_code")]
	public string? ProviderCode { get; init; }

	/// <summary>The provider's own ID of the detection (<c>provider_detection_id</c>).</summary>
	[JsonPropertyName("provider_detection_id")]
	public string? ProviderDetectionId { get; init; }

	/// <summary>The name of the plugin (<c>plugin_name</c>).</summary>
	[JsonPropertyName("plugin_name")]
	public string? PluginName { get; init; }

	/// <summary>The provider's detection code or short name (<c>detection_code</c>).</summary>
	[JsonPropertyName("detection_code")]
	public string? DetectionCode { get; init; }

	/// <summary>The ID of the reason the detection contributed (<c>reason_id</c>).</summary>
	[JsonPropertyName("reason_id")]
	public string? ReasonId { get; init; }

	/// <summary>The name of that reason (<c>reason_code_name</c>).</summary>
	[JsonPropertyName("reason_code_name")]
	public string? ReasonCodeName { get; init; }
}
