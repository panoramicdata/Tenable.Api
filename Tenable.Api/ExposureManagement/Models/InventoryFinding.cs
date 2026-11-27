using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A finding in the Exposure Management inventory.</summary>
public sealed class InventoryFinding
{
	/// <summary>The UUID of the finding (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The name, typically the name of the plugin that detected it (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The UUID of the asset the finding is on (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The state: <c>ACTIVE</c>, <c>RESURFACED</c> or <c>FIXED</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>The severity, from <c>INFO</c> to <c>CRITICAL</c> (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public string? Severity { get; init; }

	/// <summary>The extra properties requested (<c>extra_properties</c>).</summary>
	[JsonPropertyName("extra_properties")]
	public JsonElement? ExtraProperties { get; init; }
}
