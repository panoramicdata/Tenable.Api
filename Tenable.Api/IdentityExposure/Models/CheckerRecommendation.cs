using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>How to remediate what a checker detects.</summary>
public sealed class CheckerRecommendation
{
	/// <summary>The localized name of the recommendation (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The localized description of the recommendation (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>A localized executive summary of the recommendation (<c>execSummary</c>).</summary>
	[JsonPropertyName("execSummary")]
	public string? ExecSummary { get; init; }

	/// <summary>The localized details of how to implement the recommendation (<c>detail</c>).</summary>
	[JsonPropertyName("detail")]
	public string? Detail { get; init; }

	/// <summary>The resources that support the recommendation (<c>resources</c>).</summary>
	[JsonPropertyName("resources")]
	public IReadOnlyList<ResourceLink> Resources { get; init; } = [];
}
