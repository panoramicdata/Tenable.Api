using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>A tag category, such as <c>Location</c>, which groups tag values.</summary>
public sealed class TagCategory
{
	/// <summary>The category UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The category name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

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

	/// <summary>Whether Tenable reserves the category, so it cannot be changed (<c>reserved</c>).</summary>
	[JsonPropertyName("reserved")]
	public bool? Reserved { get; init; }
}
