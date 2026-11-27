using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>DNS TXT records ASM found for the sources of the inventory (<c>txt-records</c>).</summary>
public interface IAsmTxtRecords
{
	/// <summary>Finds the TXT records simple filters select (<c>POST txt-records/search</c>, read-only).</summary>
	/// <param name="options">The source, paging and sorting, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">Simple filters (no <c>and</c> or <c>or</c> groups); empty for every record.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of records.</returns>
	[Post("txt-records/search")]
	Task<TxtRecordList> SearchAsync([Query] TxtRecordSearchOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);
}
