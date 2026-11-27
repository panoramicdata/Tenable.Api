using Refit;
using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The form that searches ASM tags by name (<c>POST tags/search</c>).</summary>
public sealed class TagSearchRequest
{
	/// <summary>The text to find in tag names (<c>keyword</c>).</summary>
	[JsonPropertyName("keyword")]
	[AliasAs("keyword")]
	public required string Keyword { get; init; }
}
