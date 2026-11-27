using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>
/// Container Security exports, which read findings in bulk (<c>public/consec/api/v1/exports</c>). Each export only reads, so
/// a read-only client sends them. Each requires the <c>permConSecExportData</c> permission.
/// </summary>
public interface IEnclaveExports
{
	/// <summary>
	/// Exports the packages in each layer of images (<c>POST public/consec/api/v1/exports/images/layers</c>). Filter on
	/// <c>image.asset_id</c>, <c>image.layer_id</c>, <c>image.dummy_layers</c> or <c>image.dummy_layers_packages</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/images/layers")]
	Task<ExportResult<ImageLayerExportItem>> ExportImageLayersAsync([Body] ExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Exports the vulnerable packages of images (<c>POST public/consec/api/v1/exports/images/packages</c>). Filter on
	/// <c>image.asset_id</c>, <c>image.package_id</c> or <c>image.dummy_plugin_findings</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/images/packages")]
	Task<ExportResult<ImagePackageExportItem>> ExportImagePackagesAsync([Body] ExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Exports the vulnerabilities of images (<c>POST public/consec/api/v1/exports/images/vulns</c>). Filter on
	/// <c>image.asset_id</c> or <c>image.plugin_id</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/images/vulns")]
	Task<ExportResult<ImageVulnerabilityExportItem>> ExportImageVulnerabilitiesAsync([Body] ExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Exports the images each vulnerability was found in (<c>POST public/consec/api/v1/exports/vulns/images</c>). Filter on
	/// <c>tvdb.asset_id</c> or <c>tvdb.plugin_id</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/vulns/images")]
	Task<ExportResult<VulnerabilityImageExportItem>> ExportVulnerabilityImagesAsync([Body] ExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Exports the image layers each vulnerability was found in (<c>POST public/consec/api/v1/exports/vulns/layers</c>).
	/// Filter on <c>tvdb.layer_id</c>, <c>tvdb.plugin_id</c> or <c>tvdb.image_name</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/vulns/layers")]
	Task<ExportResult<VulnerabilityLayerExportItem>> ExportVulnerabilityLayersAsync([Body] ExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Exports the packages each vulnerability was found in (<c>POST public/consec/api/v1/exports/vulns/packages</c>). Filter
	/// on <c>tvdb.package_id</c> or <c>tvdb.plugin_id</c>.
	/// </summary>
	/// <param name="request">The fields, filter and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rows.</returns>
	[Post("public/consec/api/v1/exports/vulns/packages")]
	Task<ExportResult<VulnerabilityPackageExportItem>> ExportVulnerabilityPackagesAsync([Body] ExportRequest request, CancellationToken cancellationToken);
}
