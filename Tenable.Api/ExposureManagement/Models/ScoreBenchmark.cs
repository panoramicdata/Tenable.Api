using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>How a Cyber Exposure Score compares.</summary>
public sealed class ScoreBenchmark
{
	/// <summary>The industry benchmark (<c>industry_benchmark</c>).</summary>
	[JsonPropertyName("industry_benchmark")]
	public IndustryBenchmark? IndustryBenchmark { get; init; }

	/// <summary>The benchmark of every customer (<c>population_benchmark</c>).</summary>
	[JsonPropertyName("population_benchmark")]
	public CesScore? PopulationBenchmark { get; init; }
}
