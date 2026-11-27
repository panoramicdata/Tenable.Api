using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Declines ASM suggestions (<c>POST suggestions/decline</c>); the base of accepting them.</summary>
public class SuggestionDecisionRequest
{
	/// <summary>The suggestion IDs; empty for every suggestion the filters match (<c>ids</c>).</summary>
	[JsonPropertyName("ids")]
	public required IReadOnlyList<long> Ids { get; init; }

	/// <summary>Simple filters that select suggestions when <see cref="Ids"/> is empty (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AsmFilter>? Filters { get; init; }
}
