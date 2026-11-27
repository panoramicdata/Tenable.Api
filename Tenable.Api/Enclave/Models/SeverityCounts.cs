using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>How many vulnerabilities of each severity a Container Security layer or package has.</summary>
public sealed class SeverityCounts
{
	/// <summary>Critical (<c>CRITICAL</c>).</summary>
	[JsonPropertyName("CRITICAL")]
	public int? Critical { get; init; }

	/// <summary>High (<c>HIGH</c>).</summary>
	[JsonPropertyName("HIGH")]
	public int? High { get; init; }

	/// <summary>Medium (<c>MEDIUM</c>).</summary>
	[JsonPropertyName("MEDIUM")]
	public int? Medium { get; init; }

	/// <summary>Low (<c>LOW</c>).</summary>
	[JsonPropertyName("LOW")]
	public int? Low { get; init; }

	/// <summary>Informational (<c>INFO</c>).</summary>
	[JsonPropertyName("INFO")]
	public int? Info { get; init; }
}
