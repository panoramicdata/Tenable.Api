using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>How many ASM suggestions match (<c>POST suggestions/count</c>).</summary>
public sealed class SuggestionCount
{
	/// <summary>The count (<c>count</c>).</summary>
	[JsonPropertyName("count")]
	public int? Count { get; init; }
}
