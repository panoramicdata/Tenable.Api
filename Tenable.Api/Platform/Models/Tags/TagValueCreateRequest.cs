using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>
/// A new tag value (<c>POST tags/values</c>), in an existing category (<see cref="CategoryUuid"/>) or a new one
/// (<see cref="CategoryName"/>).
/// </summary>
public sealed class TagValueCreateRequest : TagValueRequestBase
{
	/// <summary>The category name (<c>category_name</c>); a new category is created if none has it.</summary>
	[JsonPropertyName("category_name")]
	[JsonPropertyOrder(-4)]
	public string? CategoryName { get; init; }

	/// <summary>The UUID of an existing category (<c>category_uuid</c>).</summary>
	[JsonPropertyName("category_uuid")]
	[JsonPropertyOrder(-3)]
	public string? CategoryUuid { get; init; }

	/// <summary>The description of a new category (<c>category_description</c>).</summary>
	[JsonPropertyName("category_description")]
	[JsonPropertyOrder(-2)]
	public string? CategoryDescription { get; init; }

	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	[JsonPropertyOrder(-1)]
	public required string Value { get; init; }
}
