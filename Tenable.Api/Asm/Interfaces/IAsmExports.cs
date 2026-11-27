using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>
/// ASM exports of assets and sources. Each export request returns a token; <see cref="DownloadAsync"/> fetches the file
/// (<c>assets/export/...</c>, <c>sources/export/...</c>, <c>export/download</c>).
/// </summary>
/// <remarks>Export requests only read: they build a file from the current data and change nothing.</remarks>
public interface IAsmExports
{
	/// <summary>Starts a CSV export of the assets a filter selects (<c>POST assets/export/csv</c>, read-only).</summary>
	/// <param name="request">The filters and columns.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token to download the export with.</returns>
	[Post("assets/export/csv")]
	Task<ExportToken> ExportAssetsCsvAsync([Body] AssetExportRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a JSON export of the assets a filter selects (<c>POST assets/export/json</c>, read-only).</summary>
	/// <param name="request">The filters and columns.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token to download the export with.</returns>
	[Post("assets/export/json")]
	Task<ExportToken> ExportAssetsJsonAsync([Body] AssetExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Starts an XLSX export of the assets a filter selects (<c>POST assets/export/xlsx</c>, read-only). At most 100,000
	/// assets, and HTML columns are left out.
	/// </summary>
	/// <param name="request">The filters and columns.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token to download the export with.</returns>
	[Post("assets/export/xlsx")]
	Task<ExportToken> ExportAssetsXlsxAsync([Body] AssetExportRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a CSV export of the source list (<c>POST sources/export/csv</c>, read-only).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token to download the export with.</returns>
	[Post("sources/export/csv")]
	Task<ExportToken> ExportSourcesCsvAsync(CancellationToken cancellationToken);

	/// <summary>Starts an XLSX export of the source list, at most 100,000 sources (<c>POST sources/export/xlsx</c>, read-only).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token to download the export with.</returns>
	[Post("sources/export/xlsx")]
	Task<ExportToken> ExportSourcesXlsxAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Downloads an export (<c>POST export/download</c>, read-only). Tenable answers 423 Locked while the file is still
	/// being built; retry later.
	/// </summary>
	/// <param name="request">The export token.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file, in the format the export was requested in. The caller reads and disposes it.</returns>
	[Post("export/download")]
	Task<HttpContent> DownloadAsync([Body(BodySerializationMethod.UrlEncoded)] ExportDownloadRequest request, CancellationToken cancellationToken);
}
