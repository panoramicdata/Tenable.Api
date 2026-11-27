using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>Aggregate counts of the current ASM inventory (<c>dashboard</c>).</summary>
public interface IAsmDashboard
{
	/// <summary>
	/// Counts the assets a filter selects, and buckets them by up to 10 columns (<c>POST dashboard</c>, read-only).
	/// </summary>
	/// <param name="columns">The asset properties to aggregate, comma-separated; only the first 10 are used.</param>
	/// <param name="hideNoneField">When <see langword="true"/>, omits the bucket of assets with no value; <see langword="null"/> for Tenable's default.</param>
	/// <param name="filters">The filters; empty for every asset.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The counts and the aggregations.</returns>
	/// <remarks>The definition gives this body as a bare schema reference (<c>Filters</c>) with no content type; it is sent as a JSON array of filters.</remarks>
	[Post("dashboard")]
	Task<Dashboard> GetAsync([AliasAs("columns")] string columns, [AliasAs("hideNoneField")] bool? hideNoneField, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);
}
