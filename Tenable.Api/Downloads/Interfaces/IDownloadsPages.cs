using Refit;
using Tenable.Api.Downloads.Models;

namespace Tenable.Api.Downloads.Interfaces;

/// <summary>Tenable product download pages and their files (<c>pages</c>).</summary>
public interface IDownloadsPages
{
	/// <summary>Lists the product download pages (<c>GET pages</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The pages.</returns>
	[Get("pages")]
	Task<IReadOnlyList<DownloadPage>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Lists the files of a product download page (<c>GET pages/{slug}</c>).</summary>
	/// <param name="slug">The page slug, such as <c>nessus</c>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The releases and their files, and the signing keys.</returns>
	[Get("pages/{slug}")]
	Task<DownloadPageFiles> GetFilesAsync(string slug, CancellationToken cancellationToken);

	/// <summary>Downloads a file (<c>GET pages/{slug}/files/{file}</c>). Some files need the bearer token.</summary>
	/// <param name="slug">The page slug, such as <c>nessus</c>.</param>
	/// <param name="file">The file name, such as <c>Nessus-latest-x64.msi</c>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file. The caller reads and disposes it.</returns>
	[Get("pages/{slug}/files/{file}")]
	Task<HttpContent> DownloadAsync(string slug, string file, CancellationToken cancellationToken);
}
