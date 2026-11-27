using Refit;
using Tenable.Api.Platform.Models.Paging;
using Tenable.Api.Platform.Models.Tags;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Asset tags: categories, values and their assignment to assets (<c>tags</c>). Reads require the Basic [16] role; changes
/// the Scan Operator [24] or Scan Manager [40] role, or a <c>PS.ACCT_MGMT.TAGS.*</c> privilege.
/// </summary>
public interface IPlatformTags
{
	/// <summary>Lists the tags of an asset (<c>GET tags/assets/{asset_uuid}/assignments</c>).</summary>
	/// <param name="assetUuid">The asset UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The asset's tags.</returns>
	[Get("tags/assets/{assetUuid}/assignments")]
	Task<AssetTagList> ListAssetTagsAsync(Guid assetUuid, CancellationToken cancellationToken);

	/// <summary>Adds tags to, or removes them from, assets in the background (<c>POST tags/assets/assignments</c>).</summary>
	/// <param name="request">The action, assets and tags.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The background job.</returns>
	[Post("tags/assets/assignments")]
	Task<AssetTagJob> AssignAsync([Body] AssetTagAssignmentRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the asset properties dynamic tag values can filter on (<c>GET tags/assets/filters</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("tags/assets/filters")]
	Task<AssetTagFilterList> ListAssetFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Lists tag categories (<c>GET tags/categories</c>).</summary>
	/// <param name="options">Filter, sort and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of categories.</returns>
	[Get("tags/categories")]
	Task<TagCategoryList> ListCategoriesAsync([Query] PlatformFilteredListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a tag category (<c>POST tags/categories</c>).</summary>
	/// <param name="request">The category.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created category.</returns>
	[Post("tags/categories")]
	Task<TagCategory> CreateCategoryAsync([Body] TagCategoryRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a tag category (<c>GET tags/categories/{tag_category_uuid}</c>).</summary>
	/// <param name="categoryUuid">The category UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The category.</returns>
	[Get("tags/categories/{categoryUuid}")]
	Task<TagCategory> GetCategoryAsync(Guid categoryUuid, CancellationToken cancellationToken);

	/// <summary>Changes a tag category (<c>PUT tags/categories/{tag_category_uuid}</c>).</summary>
	/// <param name="categoryUuid">The category UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The category as saved.</returns>
	[Put("tags/categories/{categoryUuid}")]
	Task<TagCategory> UpdateCategoryAsync(Guid categoryUuid, [Body] TagCategoryRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a tag category, its values and their assignments (<c>DELETE tags/categories/{tag_category_uuid}</c>).
	/// </summary>
	/// <param name="categoryUuid">The category UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the category is deleted.</returns>
	[Delete("tags/categories/{categoryUuid}")]
	Task DeleteCategoryAsync(Guid categoryUuid, CancellationToken cancellationToken);

	/// <summary>Lists tag values (<c>GET tags/values</c>).</summary>
	/// <param name="options">Filter, search, sort and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of values.</returns>
	[Get("tags/values")]
	Task<TagValueList> ListValuesAsync([Query] TagValueListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a tag value, and its category if new (<c>POST tags/values</c>).</summary>
	/// <param name="request">The value.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created value.</returns>
	[Post("tags/values")]
	Task<TagValue> CreateValueAsync([Body] TagValueCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a tag value (<c>GET tags/values/{tag_value_uuid}</c>).</summary>
	/// <param name="valueUuid">The value UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The value.</returns>
	[Get("tags/values/{valueUuid}")]
	Task<TagValue> GetValueAsync(Guid valueUuid, CancellationToken cancellationToken);

	/// <summary>Changes a tag value (<c>PUT tags/values/{tag_value_uuid}</c>).</summary>
	/// <param name="valueUuid">The value UUID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The value as saved.</returns>
	[Put("tags/values/{valueUuid}")]
	Task<TagValue> UpdateValueAsync(Guid valueUuid, [Body] TagValueUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a tag value and its assignments (<c>DELETE tags/values/{tag_value_uuid}</c>).</summary>
	/// <param name="valueUuid">The value UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the value is deleted.</returns>
	[Delete("tags/values/{valueUuid}")]
	Task DeleteValueAsync(Guid valueUuid, CancellationToken cancellationToken);

	/// <summary>Lists the assets kept out of a dynamic tag value (<c>GET tags/values/{tag_value_uuid}/exclusions</c>).</summary>
	/// <param name="valueUuid">The value UUID.</param>
	/// <param name="options">Target type and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of exclusions.</returns>
	[Get("tags/values/{valueUuid}/exclusions")]
	Task<TagExclusionList> ListExclusionsAsync(Guid valueUuid, [Query] TagExclusionListOptions? options, CancellationToken cancellationToken);

	/// <summary>Deletes several tag values and their assignments (<c>POST tags/values/delete-requests</c>).</summary>
	/// <param name="request">The values' UUIDs.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the values are deleted.</returns>
	[Post("tags/values/delete-requests")]
	Task DeleteValuesAsync([Body] TagValueDeleteRequest request, CancellationToken cancellationToken);
}
