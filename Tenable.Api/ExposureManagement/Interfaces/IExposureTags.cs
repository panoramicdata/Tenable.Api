using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>
/// Exposure Management tags (<c>api/v1/t1/tags/...</c>). In beta: the responses may change. Needs the Basic [16] role or the
/// <c>EXPOSURE_MANAGEMENT.TAG.TAG.READ</c> privilege.
/// </summary>
public interface IExposureTags
{
	/// <summary>Lists the tag properties, with their operators and values (<c>GET api/v1/t1/tags/properties</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The properties.</returns>
	[Get("api/v1/t1/tags/properties")]
	Task<InventoryPropertyList> ListPropertiesAsync(CancellationToken cancellationToken);

	/// <summary>Searches the tags (<c>POST api/v1/t1/tags/search</c>, read-only). Only the <c>simple</c> query mode is supported.</summary>
	/// <param name="options">Extra properties, paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of tags.</returns>
	[Post("api/v1/t1/tags/search")]
	Task<TagSearchResult> SearchAsync([Query] InventorySearchOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);
}
