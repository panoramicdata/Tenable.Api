using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>A search for recast rules (<c>POST v1/recast/rules/search</c>).</summary>
public sealed class RecastRuleSearchRequest
{
	/// <summary>The kinds of finding (<c>resource_type</c>): <c>HOST</c>, <c>HOST_AUDIT</c> or <c>WEBAPP</c>.</summary>
	[JsonPropertyName("resource_type")]
	public IReadOnlyList<string>? ResourceType { get; init; }

	/// <summary>The filter (<c>filter</c>).</summary>
	[JsonPropertyName("filter")]
	public ConditionGroup? Filter { get; init; }

	/// <summary>How many rules to return (<c>limit</c>); Tenable's default is 100.</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>The sort (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public IReadOnlyList<RecastRuleSort>? Sort { get; init; }

	/// <summary>The previous page's <see cref="RecastRulePagination.Next"/> (<c>next</c>); <see langword="null"/> for the first page.</summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }
}
