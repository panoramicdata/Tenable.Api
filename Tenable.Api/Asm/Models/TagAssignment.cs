using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A tag to add to or remove from assets, with the value of a custom column.</summary>
public sealed class TagAssignment
{
	/// <summary>The tag ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public required int Id { get; init; }

	/// <summary>
	/// The custom column value (<c>value</c>): a string, number, boolean, ISO 8601 date or full text. Leave it
	/// <see langword="null"/> for a plain tag, and when removing.
	/// </summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }
}
