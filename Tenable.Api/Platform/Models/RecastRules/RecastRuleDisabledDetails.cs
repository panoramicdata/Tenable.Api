using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>Whether, and why, a recast rule is turned off.</summary>
public sealed class RecastRuleDisabledDetails
{
	/// <summary>Whether the rule is off (<c>disabled</c>).</summary>
	[JsonPropertyName("disabled")]
	public bool? Disabled { get; init; }

	/// <summary>Why (<c>disabled_reason</c>).</summary>
	[JsonPropertyName("disabled_reason")]
	public string? DisabledReason { get; init; }

	/// <summary>When it was turned off (<c>disabled_at</c>), returned.</summary>
	[JsonPropertyName("disabled_at")]
	public DateTimeOffset? DisabledAt { get; init; }

	/// <summary>The UUID of the user who turned it off (<c>disabled_by</c>), returned.</summary>
	[JsonPropertyName("disabled_by")]
	public string? DisabledBy { get; init; }
}
