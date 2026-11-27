using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>A tag value, such as <c>Location: San Diego</c>, which assets are tagged with.</summary>
public sealed class TagValue
{
	/// <summary>The value UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Whether it is assigned by hand (<c>static</c>) or by its filter (<c>dynamic</c>) (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The category UUID (<c>category_uuid</c>).</summary>
	[JsonPropertyName("category_uuid")]
	public string? CategoryUuid { get; init; }

	/// <summary>The category name (<c>category_name</c>).</summary>
	[JsonPropertyName("category_name")]
	public string? CategoryName { get; init; }

	/// <summary>The category description (<c>category_description</c>).</summary>
	[JsonPropertyName("category_description")]
	public string? CategoryDescription { get; init; }

	/// <summary>When it was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>Who created it (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>When it was last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>Who last changed it (<c>updated_by</c>).</summary>
	[JsonPropertyName("updated_by")]
	public string? UpdatedBy { get; init; }

	/// <summary>Who may use and change the value (<c>access_control</c>).</summary>
	[JsonPropertyName("access_control")]
	public TagAccessControl? AccessControl { get; init; }

	/// <summary>The filter of a dynamic value (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public TagValueFilterText? Filters { get; init; }
}
