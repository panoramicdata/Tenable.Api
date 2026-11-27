using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>One possible value of an inventory property.</summary>
public sealed class InventoryPropertyValue
{
	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>Whether the value is deprecated (<c>deprecated</c>).</summary>
	[JsonPropertyName("deprecated")]
	public bool? Deprecated { get; init; }

	/// <summary>Whether the value comes from a third party (<c>third_party</c>).</summary>
	[JsonPropertyName("third_party")]
	public bool? ThirdParty { get; init; }
}
