using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>One page of recast rules.</summary>
public sealed class RecastRulePage
{
	/// <summary>The rules (<c>rules</c>).</summary>
	[JsonPropertyName("rules")]
	public IReadOnlyList<RecastRule> Rules { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public RecastRulePagination? Pagination { get; init; }
}
