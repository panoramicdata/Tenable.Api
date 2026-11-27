using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Display and risk settings of an ASM subscription (<c>extra</c>).</summary>
public sealed class SubscriptionExtra
{
	/// <summary>The columns shown (<c>columns</c>); required when creating.</summary>
	[JsonPropertyName("columns")]
	public IReadOnlyList<string>? Columns { get; init; }

	/// <summary>The view (<c>view</c>), such as <c>table</c>; required when creating.</summary>
	[JsonPropertyName("view")]
	public string? View { get; init; }

	/// <summary>How assets are grouped (<c>groupByType</c>): <c>id</c>, <c>bd.original_hostname</c> or <c>bd.ip_address</c>.</summary>
	[JsonPropertyName("groupByType")]
	public string? GroupByType { get; init; }

	/// <summary>Details (<c>details</c>).</summary>
	[JsonPropertyName("details")]
	public string? Details { get; init; }

	/// <summary>The cost of an exploit (<c>exploit_cost</c>).</summary>
	[JsonPropertyName("exploit_cost")]
	public double? ExploitCost { get; init; }

	/// <summary>The cost of a fix (<c>fix_cost</c>).</summary>
	[JsonPropertyName("fix_cost")]
	public double? FixCost { get; init; }

	/// <summary>The likelihood of an exploit (<c>exploit_likelihood</c>).</summary>
	[JsonPropertyName("exploit_likelihood")]
	public double? ExploitLikelihood { get; init; }

	/// <summary>How long an exploitation lasts (<c>exploitation_duration</c>).</summary>
	[JsonPropertyName("exploitation_duration")]
	public double? ExploitationDuration { get; init; }

	/// <summary>The severity (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public SubscriptionSeverity? Severity { get; init; }
}
