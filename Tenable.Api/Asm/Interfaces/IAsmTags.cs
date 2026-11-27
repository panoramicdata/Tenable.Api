using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>ASM tags and custom columns, and tagging assets (<c>tags</c>, <c>tag/...</c>).</summary>
public interface IAsmTags
{
	/// <summary>Lists the tags (<c>GET tags</c>).</summary>
	/// <param name="recent">When <see langword="true"/>, only the 10 most recently updated tags; <see langword="null"/> for all.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The tags.</returns>
	[Get("tags")]
	Task<IReadOnlyList<Tag>> ListAsync([AliasAs("recent")] bool? recent, CancellationToken cancellationToken);

	/// <summary>Finds the tags whose names contain a keyword (<c>POST tags/search</c>, read-only).</summary>
	/// <param name="request">The keyword.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The matching tags.</returns>
	[Post("tags/search")]
	Task<IReadOnlyList<Tag>> SearchAsync([Body(BodySerializationMethod.UrlEncoded)] TagSearchRequest request, CancellationToken cancellationToken);

	/// <summary>Creates a tag, or a custom column when a value type is given (<c>POST tag/create</c>).</summary>
	/// <param name="request">The tag.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created tag.</returns>
	[Post("tag/create")]
	Task<Tag> CreateAsync([Body(BodySerializationMethod.UrlEncoded)] TagCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Renames a tag (<c>POST tag/{id}/edit</c>).</summary>
	/// <param name="id">The tag ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows changed.</returns>
	[Post("tag/{id}/edit")]
	Task<RowsResult> UpdateAsync(int id, [Body(BodySerializationMethod.UrlEncoded)] TagUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a tag (<c>POST tag/{id}/delete</c>).</summary>
	/// <param name="id">The tag ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many rows were deleted.</returns>
	[Post("tag/{id}/delete")]
	Task<RowsResult> DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Adds every tag to every asset given by ID (<c>POST tags/bulkadd</c>).</summary>
	/// <param name="request">The assets and tags.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many assignments were added, and the asset IDs not found.</returns>
	[Post("tags/bulkadd")]
	Task<TagBulkResult> AddToAssetsAsync([Body] TagAssetsRequest request, CancellationToken cancellationToken);

	/// <summary>Adds every tag to every asset a filter selects (<c>POST tags/bulkaddfilter</c>).</summary>
	/// <param name="request">The tags and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many assignments were added.</returns>
	[Post("tags/bulkaddfilter")]
	Task<TagBulkResult> AddToFilteredAssetsAsync([Body] TagFilterRequest request, CancellationToken cancellationToken);

	/// <summary>Removes every tag from every asset given by ID (<c>POST tags/bulkremove</c>).</summary>
	/// <param name="request">The assets and tags (values are ignored).</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many assignments were removed, and the asset IDs not found.</returns>
	[Post("tags/bulkremove")]
	Task<TagBulkResult> RemoveFromAssetsAsync([Body] TagAssetsRequest request, CancellationToken cancellationToken);

	/// <summary>Removes every tag from every asset a filter selects (<c>POST tags/bulkremovefilter</c>).</summary>
	/// <param name="request">The tags and filters (values are ignored).</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many assignments were removed.</returns>
	[Post("tags/bulkremovefilter")]
	Task<TagBulkResult> RemoveFromFilteredAssetsAsync([Body] TagFilterRequest request, CancellationToken cancellationToken);
}
