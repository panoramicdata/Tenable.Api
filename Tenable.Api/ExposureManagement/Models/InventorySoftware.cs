using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Software installed on inventory assets.</summary>
public sealed class InventorySoftware
{
	/// <summary>The name of the software (<c>application</c>).</summary>
	[JsonPropertyName("application")]
	public string? Application { get; init; }

	/// <summary>The publisher (<c>publisher</c>).</summary>
	[JsonPropertyName("publisher")]
	public string? Publisher { get; init; }

	/// <summary>The types, such as <c>APPLICATION</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public IReadOnlyList<string> Types { get; init; } = [];

	/// <summary>The number of devices with the software (<c>devices_count</c>).</summary>
	[JsonPropertyName("devices_count")]
	public int? DevicesCount { get; init; }

	/// <summary>The extra properties requested (<c>extra_properties</c>).</summary>
	[JsonPropertyName("extra_properties")]
	public JsonElement? ExtraProperties { get; init; }
}
