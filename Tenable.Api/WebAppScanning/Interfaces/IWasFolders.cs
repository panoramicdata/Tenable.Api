using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>The current user's Web App Scanning folders (<c>was/v2/folders/...</c>).</summary>
public interface IWasFolders
{
	/// <summary>Lists the current user's custom folders (<c>GET was/v2/folders</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The folders.</returns>
	[Get("was/v2/folders")]
	Task<IReadOnlyList<WasFolder>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a custom folder for the current user (<c>POST was/v2/folders</c>).</summary>
	/// <param name="request">The folder name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The folder.</returns>
	[Post("was/v2/folders")]
	Task<WasFolder> CreateAsync([Body] WasFolderRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Renames one of the current user's folders (<c>PUT was/v2/folders/{folder_id}</c>). Tenable-provided folders and
	/// other users' folders cannot be renamed.
	/// </summary>
	/// <param name="folderId">The folder UUID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The folder.</returns>
	[Put("was/v2/folders/{folderId}")]
	Task<WasFolder> UpdateAsync(Guid folderId, [Body] WasFolderRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a folder, moving its scan configurations to the Trash folder (<c>DELETE was/v2/folders/{folder_id}</c>).
	/// Tenable-provided folders cannot be deleted.
	/// </summary>
	/// <param name="folderId">The folder UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the deletion.</returns>
	[Delete("was/v2/folders/{folderId}")]
	Task DeleteAsync(Guid folderId, CancellationToken cancellationToken);
}
