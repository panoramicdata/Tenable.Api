using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>A tag category to create (<c>POST tags/categories</c>) or its new values (<c>PUT tags/categories/{tag_category_uuid}</c>).</summary>
public sealed class TagCategoryRequest
{
	/// <summary>The category name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }
}
