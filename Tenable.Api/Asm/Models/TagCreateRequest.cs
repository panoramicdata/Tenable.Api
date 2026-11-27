using Refit;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The form that creates an ASM tag (<c>POST tag/create</c>).</summary>
public sealed class TagCreateRequest
{
	/// <summary>The tag name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	[AliasAs("name")]
	public required string Name { get; init; }

	/// <summary>
	/// The value type (<c>value_type</c>). Leave it <see langword="null"/> for a plain tag; set it to create a custom column.
	/// </summary>
	[JsonPropertyName("value_type")]
	[AliasAs("value_type")]
	public TagValueType? ValueType { get; init; }
}
