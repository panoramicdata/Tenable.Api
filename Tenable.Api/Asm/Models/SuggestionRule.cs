using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A rule that led ASM to a suggestion.</summary>
public sealed class SuggestionRule
{
	/// <summary>The rule (<c>rule</c>).</summary>
	[JsonPropertyName("rule")]
	public string? Rule { get; init; }

	/// <summary>What it means (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }
}
