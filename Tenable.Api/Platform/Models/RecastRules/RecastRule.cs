using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>A recast rule, which changes the severity of, accepts, or changes the result of matching findings.</summary>
public sealed class RecastRule : RecastRuleBase
{
	/// <summary>The rule ID (<c>rule_id</c>).</summary>
	[JsonPropertyName("rule_id")]
	public string? RuleId { get; init; }

	/// <summary>The kind of finding (<c>resource_type</c>): <c>HOST</c>, <c>HOST_AUDIT</c> or <c>WEBAPP</c>.</summary>
	[JsonPropertyName("resource_type")]
	public string? ResourceType { get; init; }

	/// <summary>What the rule does (<c>rule_value</c>).</summary>
	[JsonPropertyName("rule_value")]
	public RecastRuleValue? RuleValue { get; init; }

	/// <summary>The container (<c>container_id</c>).</summary>
	[JsonPropertyName("container_id")]
	public string? ContainerId { get; init; }

	/// <summary>The UUID of the user who created it (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>The UUID of the user who last changed it (<c>updated_by</c>).</summary>
	[JsonPropertyName("updated_by")]
	public string? UpdatedBy { get; init; }

	/// <summary>When it was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When it was last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When it was last applied to findings (<c>last_processed_at</c>).</summary>
	[JsonPropertyName("last_processed_at")]
	public DateTimeOffset? LastProcessedAt { get; init; }
}
