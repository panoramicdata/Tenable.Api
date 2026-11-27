using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>POST txt-records/search</c>.</summary>
public sealed class TxtRecordSearchOptions : AsmSortOptions
{
	/// <summary>Only records of this source (<c>source_id</c>).</summary>
	[AliasAs("source_id")]
	public int? SourceId { get; init; }

	/// <summary>How many records to return (<c>limit</c>); Tenable's default is 25.</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }
}
