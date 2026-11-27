using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>An OWASP category of a vulnerability.</summary>
public sealed class WasOwaspCategory
{
	/// <summary>The category, such as <c>A1</c> or <c>API1</c> (<c>category</c>).</summary>
	[JsonPropertyName("category")]
	public string? Category { get; init; }

	/// <summary>The year of the OWASP list (<c>year</c>).</summary>
	[JsonPropertyName("year")]
	public string? Year { get; init; }
}
