using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The share of assets at each risk level.</summary>
public sealed class AssetRiskBreakdown
{
	/// <summary>The percentage with critical vulnerabilities (<c>critical</c>).</summary>
	[JsonPropertyName("critical")]
	public double? Critical { get; init; }

	/// <summary>The percentage with high vulnerabilities (<c>high</c>).</summary>
	[JsonPropertyName("high")]
	public double? High { get; init; }

	/// <summary>The percentage with medium or low vulnerabilities (<c>medium_low</c>).</summary>
	[JsonPropertyName("medium_low")]
	public double? MediumLow { get; init; }
}
