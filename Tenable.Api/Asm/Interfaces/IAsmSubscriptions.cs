using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>
/// ASM subscriptions (smart folders): saved filters that raise alerts as matching assets appear
/// (<c>smartfolder/...</c>, <c>smartfolders...</c>).
/// </summary>
public interface IAsmSubscriptions
{
	/// <summary>Lists the subscriptions (<c>GET smartfolders</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The subscriptions.</returns>
	[Get("smartfolders")]
	Task<IReadOnlyList<Subscription>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets one page of the assets a subscription selects (<c>GET smartfolder/{id}</c>).</summary>
	/// <param name="id">The subscription ID.</param>
	/// <param name="limit">How many assets to return, 1 to 10,000.</param>
	/// <param name="options">Paging, sorting and columns, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of assets.</returns>
	[Get("smartfolder/{id}")]
	Task<AssetPage> GetAssetsAsync(int id, [AliasAs("limit")] int limit, [Query] AssetPageOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets one page of the assets recently added to a subscription (<c>GET smartfolder/{id}/recent</c>).</summary>
	/// <param name="id">The subscription ID.</param>
	/// <param name="limit">How many assets to return, 1 to 10,000.</param>
	/// <param name="options">Paging, sorting and columns, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of assets.</returns>
	[Get("smartfolder/{id}/recent")]
	Task<AssetPage> GetRecentAssetsAsync(int id, [AliasAs("limit")] int limit, [Query] AssetPageOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets how the assets of a subscription changed, day by day (<c>GET smartfolder/{id}/history</c>).</summary>
	/// <param name="id">The subscription ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The history.</returns>
	[Get("smartfolder/{id}/history")]
	Task<SubscriptionHistory> GetHistoryAsync(int id, CancellationToken cancellationToken);

	/// <summary>Creates a subscription (<c>POST smartfolder/create</c>).</summary>
	/// <param name="request">The name, filters and settings.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new subscription's ID and name.</returns>
	[Post("smartfolder/create")]
	Task<Subscription> CreateAsync([Body] SubscriptionCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Changes a subscription (<c>POST smartfolder/{id}/edit</c>).</summary>
	/// <param name="id">The subscription ID.</param>
	/// <param name="request">The fields to change.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows changed.</returns>
	[Post("smartfolder/{id}/edit")]
	Task<RowsResult> UpdateAsync(int id, [Body] SubscriptionUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Applies the same notifications to several subscriptions (<c>POST smartfolders/bulkedit</c>).</summary>
	/// <param name="request">The subscription IDs and the change.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows changed.</returns>
	[Post("smartfolders/bulkedit")]
	Task<RowsResult> UpdateManyAsync([Body] SubscriptionBulkUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a subscription (<c>POST smartfolder/{id}/delete</c>).</summary>
	/// <param name="id">The subscription ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows were deleted.</returns>
	[Post("smartfolder/{id}/delete")]
	Task<RowsResult> DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Deletes several subscriptions (<c>POST smartfolders/bulkdelete</c>).</summary>
	/// <param name="request">The subscription IDs.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows were deleted, or <see langword="null"/> when Tenable answers 204 because none were.</returns>
	/// <remarks>The definition offers JSON, form and octet-stream bodies; this sends JSON.</remarks>
	[Post("smartfolders/bulkdelete")]
	Task<RowsResult?> DeleteManyAsync([Body] SubscriptionIdsRequest request, CancellationToken cancellationToken);
}
