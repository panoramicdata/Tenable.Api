using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Why ASM made a suggestion.</summary>
public sealed class SuggestionDetails
{
	/// <summary>The rules that matched (<c>rules</c>).</summary>
	[JsonPropertyName("rules")]
	public IReadOnlyList<SuggestionRule> Rules { get; init; } = [];
}
