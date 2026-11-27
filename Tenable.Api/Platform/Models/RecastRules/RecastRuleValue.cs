using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>What a recast rule does to the findings it matches.</summary>
public sealed class RecastRuleValue
{
	/// <summary>
	/// The action (<c>action</c>): <c>RECAST</c> or <c>ACCEPT</c> for vulnerabilities, <c>CHANGE_RESULT</c> or
	/// <c>ACCEPT_RESULT</c> for audit (compliance) findings.
	/// </summary>
	[JsonPropertyName("action")]
	public string? Action { get; init; }

	/// <summary>
	/// The severity the findings have (<c>original_severity</c>): <c>NONE</c>, <c>LOW</c>, <c>MEDIUM</c>, <c>HIGH</c>,
	/// <c>CRITICAL</c> or <c>MIXED</c>.
	/// </summary>
	[JsonPropertyName("original_severity")]
	public string? OriginalSeverity { get; init; }

	/// <summary>The severity to give them (<c>severity</c>), for <c>RECAST</c>.</summary>
	[JsonPropertyName("severity")]
	public string? Severity { get; init; }

	/// <summary>The compliance result to give them (<c>compliance_result</c>): <c>PASSED</c>, <c>FAILED</c> or <c>WARNING</c>.</summary>
	[JsonPropertyName("compliance_result")]
	public string? ComplianceResult { get; init; }

	/// <summary>A comment (<c>comment</c>).</summary>
	[JsonPropertyName("comment")]
	public string? Comment { get; init; }

	/// <summary>Whether the findings are false positives (<c>false_positive</c>), for <c>ACCEPT</c>.</summary>
	[JsonPropertyName("false_positive")]
	public bool? FalsePositive { get; init; }
}
