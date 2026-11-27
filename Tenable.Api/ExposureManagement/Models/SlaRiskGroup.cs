using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The risks on one side of the SLA.</summary>
public sealed class SlaRiskGroup
{
	/// <summary>The number of risks (<c>number_of_risks</c>).</summary>
	[JsonPropertyName("number_of_risks")]
	public int? NumberOfRisks { get; init; }

	/// <summary>Their percentage of every risk (<c>percentage_of_total</c>).</summary>
	[JsonPropertyName("percentage_of_total")]
	public double? PercentageOfTotal { get; init; }

	/// <summary>The tags, data categories and exposure classes of the risks (<c>business_context</c>).</summary>
	[JsonPropertyName("business_context")]
	public SlaBusinessContext? BusinessContext { get; init; }
}
