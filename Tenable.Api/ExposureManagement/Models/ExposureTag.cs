using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A tag in Exposure Management.</summary>
public sealed class ExposureTag
{
	/// <summary>The UUID of the tag (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public Guid? Id { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The product the tag comes from, such as <c>TENABLE_IO</c> (<c>product</c>).</summary>
	[JsonPropertyName("product")]
	public string? Product { get; init; }

	/// <summary><c>DYNAMIC</c> or <c>STATIC</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The number of assets with the tag (<c>asset_count</c>).</summary>
	[JsonPropertyName("asset_count")]
	public int? AssetCount { get; init; }

	/// <summary>The number of weaknesses (<c>total_weakness_count</c>).</summary>
	[JsonPropertyName("total_weakness_count")]
	public int? TotalWeaknessCount { get; init; }

	/// <summary>The number of weaknesses at each severity (<c>weakness_severity_counts</c>).</summary>
	[JsonPropertyName("weakness_severity_counts")]
	public WeaknessSeverityCounts? WeaknessSeverityCounts { get; init; }

	/// <summary>The extra properties requested (<c>extra_properties</c>).</summary>
	[JsonPropertyName("extra_properties")]
	public JsonElement? ExtraProperties { get; init; }
}
