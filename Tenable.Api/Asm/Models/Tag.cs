using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An ASM tag, or custom column when <see cref="ValueType"/> is set.</summary>
public sealed class Tag
{
	/// <summary>The tag ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The tag name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The display order (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public int? Order { get; init; }

	/// <summary>When the tag was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>The tag's hash (<c>hash</c>).</summary>
	[JsonPropertyName("hash")]
	public string? Hash { get; init; }

	/// <summary>
	/// The value type of a custom column (<c>value_type</c>); <see langword="null"/> for a plain tag.
	/// </summary>
	[JsonPropertyName("value_type")]
	public TagValueType? ValueType { get; init; }
}
