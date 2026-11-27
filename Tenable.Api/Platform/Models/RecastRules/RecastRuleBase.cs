using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>The fields shared by a recast rule as read and as sent.</summary>
public abstract class RecastRuleBase
{
	/// <summary>The rule name (<c>rule_name</c>).</summary>
	[JsonPropertyName("rule_name")]
	public string? RuleName { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>When the rule stops applying (<c>expires_at</c>).</summary>
	[JsonPropertyName("expires_at")]
	public DateTimeOffset? ExpiresAt { get; init; }

	/// <summary>Whether, and why, the rule is turned off (<c>disabled_details</c>).</summary>
	[JsonPropertyName("disabled_details")]
	public RecastRuleDisabledDetails? DisabledDetails { get; init; }

	/// <summary>The findings the rule applies to (<c>filter</c>), from <see cref="Interfaces.IPlatformRecastRules.ListFiltersAsync"/>.</summary>
	[JsonPropertyName("filter")]
	public ConditionGroup? Filter { get; init; }
}
