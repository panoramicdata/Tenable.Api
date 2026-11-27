using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A filter of a Web App Scanning search: one condition, or conditions that must all (<c>AND</c>) or any (<c>OR</c>) match.</summary>
/// <remarks>
/// Use <see cref="Field"/>, <see cref="Operator"/> and <see cref="Value"/> for one condition, or <see cref="And"/> or
/// <see cref="Or"/> for several; an empty filter (sent as <c>{}</c>) matches everything. The fields, operators and values
/// each search supports are listed by the matching <c>IWasFilters</c> operation.
/// </remarks>
public sealed class WasFilter
{
	/// <summary>The field to filter on (<c>field</c>).</summary>
	[JsonPropertyName("field")]
	public string? Field { get; init; }

	/// <summary>The comparison operator, such as <c>eq</c> or <c>match</c> (<c>operator</c>).</summary>
	[JsonPropertyName("operator")]
	public string? Operator { get; init; }

	/// <summary>The value to compare with (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>Conditions that must all match (<c>AND</c>).</summary>
	[JsonPropertyName("AND")]
	public IReadOnlyList<WasFilter>? And { get; init; }

	/// <summary>Conditions of which at least one must match (<c>OR</c>).</summary>
	[JsonPropertyName("OR")]
	public IReadOnlyList<WasFilter>? Or { get; init; }
}
