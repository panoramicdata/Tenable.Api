using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An asset in the Exposure Management inventory.</summary>
public sealed class InventoryAsset
{
	/// <summary>The UUID of the asset (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The class, such as <c>DEVICE</c> or <c>ACCOUNT</c> (<c>asset_class</c>).</summary>
	[JsonPropertyName("asset_class")]
	public string? AssetClass { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The Asset Exposure Score (<c>aes</c>).</summary>
	[JsonPropertyName("aes")]
	public int? Aes { get; init; }

	/// <summary>The Asset Criticality Rating (<c>acr</c>).</summary>
	[JsonPropertyName("acr")]
	public int? Acr { get; init; }

	/// <summary>The extra properties requested (<c>extra_properties</c>).</summary>
	[JsonPropertyName("extra_properties")]
	public JsonElement? ExtraProperties { get; init; }
}
