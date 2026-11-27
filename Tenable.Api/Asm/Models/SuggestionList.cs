using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of ASM suggestions (<c>POST suggestions/list</c>).</summary>
public sealed class SuggestionList
{
	/// <summary>The suggestions (<c>suggestions</c>).</summary>
	[JsonPropertyName("suggestions")]
	public IReadOnlyList<Suggestion> Suggestions { get; init; } = [];

	/// <summary>How many suggestions match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
