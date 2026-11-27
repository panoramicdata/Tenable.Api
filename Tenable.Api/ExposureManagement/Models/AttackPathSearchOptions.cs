using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>POST api/v1/t1/apa/top-attack-paths/search</c>.</summary>
public sealed class AttackPathSearchOptions : ExposurePageOptions
{
	/// <summary>Whether to generate AI summaries for paths that have none; Tenable's default is <see langword="false"/> (<c>run_ai_summarization</c>).</summary>
	[AliasAs("run_ai_summarization")]
	public bool? RunAiSummarization { get; init; }

	/// <summary>Whether to leave out resolved paths (done, chain prevented, accepted); Tenable's default is <see langword="true"/> (<c>exclude_resolved</c>).</summary>
	[AliasAs("exclude_resolved")]
	public bool? ExcludeResolved { get; init; }
}
