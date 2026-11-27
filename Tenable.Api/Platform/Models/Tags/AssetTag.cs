using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>A tag value assigned to an asset.</summary>
public sealed class AssetTag
{
	/// <summary>The asset UUID (<c>asset_uuid</c>).</summary>
	[JsonPropertyName("asset_uuid")]
	public string? AssetUuid { get; init; }

	/// <summary>The tag value UUID (<c>value_uuid</c>).</summary>
	[JsonPropertyName("value_uuid")]
	public string? ValueUuid { get; init; }

	/// <summary>The tag value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The category UUID (<c>category_uuid</c>).</summary>
	[JsonPropertyName("category_uuid")]
	public string? CategoryUuid { get; init; }

	/// <summary>The category name (<c>category_name</c>).</summary>
	[JsonPropertyName("category_name")]
	public string? CategoryName { get; init; }

	/// <summary>The container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The product that assigned it (<c>product</c>).</summary>
	[JsonPropertyName("product")]
	public string? Product { get; init; }

	/// <summary>How it was assigned (<c>source</c>): <c>static</c> or <c>dynamic</c>.</summary>
	[JsonPropertyName("source")]
	public string? Source { get; init; }

	/// <summary>When it was assigned (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>Who assigned it (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }
}
