using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A checker, one of the Indicators of Exposure (IoEs) that Identity Exposure evaluates.</summary>
public sealed class Checker
{
	/// <summary>The ID of the checker (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The code name of the checker, for example <c>C-PASSWORD-DONT-EXPIRE</c> (<c>codename</c>).</summary>
	[JsonPropertyName("codename")]
	public string? Codename { get; init; }

	/// <summary>The ID of the category that the checker belongs to (<c>categoryId</c>).</summary>
	[JsonPropertyName("categoryId")]
	public int? CategoryId { get; init; }

	/// <summary>The relative cost of remediating the checker's findings (<c>remediationCost</c>).</summary>
	[JsonPropertyName("remediationCost")]
	public int? RemediationCost { get; init; }

	/// <summary>The localized name of the checker (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The localized description of the checker (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>A localized executive summary of the checker's findings (<c>execSummary</c>).</summary>
	[JsonPropertyName("execSummary")]
	public string? ExecSummary { get; init; }

	/// <summary>The localized technical details about the weakness that the checker looks for (<c>vulnerabilityDetail</c>).</summary>
	[JsonPropertyName("vulnerabilityDetail")]
	public CheckerVulnerabilityDetail? VulnerabilityDetail { get; init; }

	/// <summary>The attacker tools known to exploit the weaknesses that the checker looks for (<c>attackerKnownTools</c>).</summary>
	[JsonPropertyName("attackerKnownTools")]
	public IReadOnlyList<AttackerKnownTool> AttackerKnownTools { get; init; } = [];

	/// <summary>The resources that explain the weaknesses that the checker looks for (<c>resources</c>).</summary>
	[JsonPropertyName("resources")]
	public IReadOnlyList<ResourceLink> Resources { get; init; } = [];

	/// <summary>The recommendation for remediating the checker's findings (<c>recommendation</c>).</summary>
	[JsonPropertyName("recommendation")]
	public CheckerRecommendation? Recommendation { get; init; }
}
