using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The fields shared by creating and changing a tag value.</summary>
public abstract class TagValueRequestBase
{
	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Who may use and change the value (<c>access_control</c>).</summary>
	[JsonPropertyName("access_control")]
	public TagAccessControl? AccessControl { get; init; }

	/// <summary>The filter that makes the value dynamic (<c>filters</c>); <see langword="null"/> for a static value.</summary>
	[JsonPropertyName("filters")]
	public TagValueFilters? Filters { get; init; }
}
