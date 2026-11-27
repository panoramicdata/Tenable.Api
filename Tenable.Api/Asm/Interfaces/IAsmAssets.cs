using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>ASM assets: reading them, and moving, copying and archiving them in bulk (<c>asset/...</c>, <c>assets</c>).</summary>
public interface IAsmAssets
{
	/// <summary>Gets an asset (<c>GET asset/{id}</c>).</summary>
	/// <param name="id">The asset ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The asset.</returns>
	[Get("asset/{id}")]
	Task<Asset> GetAsync(string id, CancellationToken cancellationToken);

	/// <summary>Gets the history of an asset (<c>GET asset/{id}/history</c>).</summary>
	/// <param name="id">The asset ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The asset's events.</returns>
	[Get("asset/{id}/history")]
	Task<AssetHistory> GetHistoryAsync(string id, CancellationToken cancellationToken);

	/// <summary>Gets why an asset has its severity ranking (<c>GET asset/{id}/severity-breakdown</c>).</summary>
	/// <param name="id">The asset ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ranking, its criteria and the highest-scoring CVE.</returns>
	[Get("asset/{id}/severity-breakdown")]
	Task<AssetSeverityBreakdown> GetSeverityBreakdownAsync(string id, CancellationToken cancellationToken);

	/// <summary>Gets several assets by ID (<c>POST assets</c>, read-only).</summary>
	/// <param name="assetIds">The asset IDs.</param>
	/// <param name="columns">The asset properties to return, comma-separated, or <see langword="null"/> for all.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The assets found.</returns>
	[Post("assets")]
	Task<IReadOnlyList<Asset>> ListAsync([Body] IReadOnlyList<string> assetIds, [AliasAs("columns")] string? columns, CancellationToken cancellationToken);

	/// <summary>Lists the archived assets a filter selects, one page at a time (<c>POST hiddenassets</c>, read-only).</summary>
	/// <param name="limit">How many assets to return, 1 to 10,000.</param>
	/// <param name="options">Paging, sorting and columns, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">The filters; empty for every archived asset.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of archived assets.</returns>
	/// <remarks>The definition gives this body as a bare schema reference (<c>Filters</c>) with no content type; it is sent as a JSON array of filters.</remarks>
	[Post("hiddenassets")]
	Task<ArchivedAssetPage> ListArchivedAsync([AliasAs("limit")] int limit, [Query] AssetPageOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);

	/// <summary>
	/// Moves assets, given by ID, to another inventory, archiving them in this one, or copies them
	/// (<c>POST asset/bulkmove</c>).
	/// </summary>
	/// <param name="request">The target inventory and up to 100 asset IDs.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Post("asset/bulkmove")]
	Task<StatusResult> MoveAsync([Body] AssetMoveRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Moves the assets a filter selects to another inventory, archiving them in this one, or copies them
	/// (<c>POST asset/bulkmovefilter</c>).
	/// </summary>
	/// <param name="request">The target inventory and the filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Post("asset/bulkmovefilter")]
	Task<StatusResult> MoveFilteredAsync([Body] AssetFilterMoveRequest request, CancellationToken cancellationToken);

	/// <summary>Archives or unarchives assets given by ID (<c>POST asset/hide</c>).</summary>
	/// <param name="changes">Each asset and whether to archive it.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Post("asset/hide")]
	Task<StatusResult> ArchiveAsync([Body] IReadOnlyList<AssetArchiveChange> changes, CancellationToken cancellationToken);

	/// <summary>
	/// Archives the assets a filter selects, or unarchives them when the filters include <c>hidden</c> is <c>true</c>
	/// (<c>POST asset/hidefilter</c>).
	/// </summary>
	/// <param name="filters">The filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Post("asset/hidefilter")]
	Task<StatusResult> ArchiveFilteredAsync([Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);
}
