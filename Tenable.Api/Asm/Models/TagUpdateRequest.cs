using Refit;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The form that renames an ASM tag (<c>POST tag/{id}/edit</c>).</summary>
public sealed class TagUpdateRequest
{
	/// <summary>The new tag name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	[AliasAs("name")]
	public required string Name { get; init; }
}
