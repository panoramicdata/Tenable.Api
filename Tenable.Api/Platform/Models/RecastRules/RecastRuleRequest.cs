using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>A recast rule to create (<c>POST v1/recast/rules</c>) or its new values (<c>PUT v1/recast/rules/{rule_id}</c>).</summary>
/// <remarks>The definition requires <see cref="RecastRuleBase.Filter"/> too.</remarks>
public sealed class RecastRuleRequest : RecastRuleBase
{
	/// <summary>The kind of finding (<c>resource_type</c>): <c>HOST</c>, <c>HOST_AUDIT</c> or <c>WEBAPP</c>.</summary>
	[JsonPropertyName("resource_type")]
	public required string ResourceType { get; init; }

	/// <summary>What the rule does (<c>rule_value</c>); <see cref="RecastRuleValue.Action"/> is required.</summary>
	[JsonPropertyName("rule_value")]
	public required RecastRuleValue RuleValue { get; init; }
}
