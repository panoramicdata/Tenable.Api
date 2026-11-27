using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>ASM inventories, and the assets of the current one (<c>inventories/...</c>, <c>inventory...</c>).</summary>
public interface IAsmInventories
{
	/// <summary>Lists the inventories of the user (<c>GET inventories/list</c>).</summary>
	/// <param name="options">Paging, search and sorting, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of inventories, and the current inventory.</returns>
	[Get("inventories/list")]
	Task<InventoryList> ListAsync([Query] InventoryListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates an inventory (<c>POST inventories/create</c>).</summary>
	/// <param name="inventoryName">The name, up to 255 characters.</param>
	/// <param name="templateInventoryId">An inventory to inherit properties from, or <see langword="null"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new inventory's ID, name and API key.</returns>
	[Post("inventories/create")]
	Task<Inventory> CreateAsync([AliasAs("inventory_name")] string inventoryName, [AliasAs("template_inventory_id")] int? templateInventoryId, CancellationToken cancellationToken);

	/// <summary>Removes the current user from an inventory (<c>POST inventories/delete</c>).</summary>
	/// <param name="inventoryId">The inventory ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows were deleted.</returns>
	[Post("inventories/delete")]
	Task<RowsResult> LeaveAsync([AliasAs("inventory_id")] int inventoryId, CancellationToken cancellationToken);

	/// <summary>Lists the assets of the current inventory a filter selects, one page at a time (<c>POST inventory</c>, read-only).</summary>
	/// <param name="limit">How many assets to return, 1 to 10,000.</param>
	/// <param name="options">Paging, sorting and columns, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">The filters; empty for every asset.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of assets, with counts.</returns>
	/// <remarks>The definition gives this body as a bare schema reference (<c>Filters</c>) with no content type; it is sent as a JSON array of filters.</remarks>
	[Post("inventory")]
	Task<InventoryAssetPage> ListAssetsAsync([AliasAs("limit")] int limit, [Query] AssetPageOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);

	/// <summary>Changes the name, description and discovery settings of the current inventory (<c>PATCH inventory/current</c>).</summary>
	/// <param name="settings">The settings to change; unset ones are unchanged.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings after the change.</returns>
	[Patch("inventory/current")]
	Task<InventorySettings> UpdateCurrentAsync([Body] InventorySettings settings, CancellationToken cancellationToken);

	/// <summary>Gets the asset limit of the current inventory (<c>GET inventory/limit</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The limit and whether it is reached.</returns>
	[Get("inventory/limit")]
	Task<AssetLimit> GetAssetLimitAsync(CancellationToken cancellationToken);
}
