using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>
/// The Exposure Management inventory: assets, findings and software, and the properties they can be filtered on
/// (<c>api/v1/t1/inventory/...</c>). In beta: the responses may change. The searches only read.
/// </summary>
/// <remarks>Needs the Basic [16] role or the <c>EXPOSURE_MANAGEMENT.INVENTORY.INVENTORY.READ</c> privilege.</remarks>
public interface IExposureInventory
{
	/// <summary>Lists the asset properties, with their operators and values (<c>GET api/v1/t1/inventory/assets/properties</c>).</summary>
	/// <param name="options">The asset classes; <see langword="null"/> for every class.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The properties.</returns>
	[Get("api/v1/t1/inventory/assets/properties")]
	Task<InventoryPropertyList> ListAssetPropertiesAsync([Query] AssetPropertyOptions? options, CancellationToken cancellationToken);

	/// <summary>Searches the assets (<c>POST api/v1/t1/inventory/assets/search</c>, read-only).</summary>
	/// <param name="options">Extra properties, paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of assets.</returns>
	[Post("api/v1/t1/inventory/assets/search")]
	Task<AssetSearchResult> SearchAssetsAsync([Query] InventorySearchOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the finding properties, with their operators and values (<c>GET api/v1/t1/inventory/findings/properties</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The properties.</returns>
	[Get("api/v1/t1/inventory/findings/properties")]
	Task<InventoryPropertyList> ListFindingPropertiesAsync(CancellationToken cancellationToken);

	/// <summary>Searches the findings (<c>POST api/v1/t1/inventory/findings/search</c>, read-only). Only the <c>simple</c> query mode is supported.</summary>
	/// <param name="options">Extra properties, paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of findings.</returns>
	[Post("api/v1/t1/inventory/findings/search")]
	Task<FindingSearchResult> SearchFindingsAsync([Query] InventorySearchOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the software properties, with their operators and values (<c>GET api/v1/t1/inventory/software/properties</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The properties.</returns>
	[Get("api/v1/t1/inventory/software/properties")]
	Task<InventoryPropertyList> ListSoftwarePropertiesAsync(CancellationToken cancellationToken);

	/// <summary>Searches the installed software (<c>POST api/v1/t1/inventory/software/search</c>, read-only). Only the <c>simple</c> query mode is supported.</summary>
	/// <param name="options">Extra properties, paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of software.</returns>
	[Post("api/v1/t1/inventory/software/search")]
	Task<SoftwareSearchResult> SearchSoftwareAsync([Query] InventorySearchOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);
}
