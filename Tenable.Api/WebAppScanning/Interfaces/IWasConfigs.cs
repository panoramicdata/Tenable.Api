using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>Web App Scanning scan configurations (<c>was/v2/configs/...</c>, <c>api/v3/export/configs/...</c>).</summary>
public interface IWasConfigs
{
	/// <summary>Searches the scan configurations, with each one's last scan (<c>POST was/v2/configs/search</c>, read-only).</summary>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="WasFilter"/> matches every configuration.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of configurations.</returns>
	[Post("was/v2/configs/search")]
	Task<WasPage<WasScanConfigSummary>> SearchAsync([Query] WasPageOptions? options, [Body] WasFilter filter, CancellationToken cancellationToken);

	/// <summary>Gets a scan configuration (<c>GET was/v2/configs/{config_id}</c>).</summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The configuration.</returns>
	[Get("was/v2/configs/{configId}")]
	Task<WasScanConfig> GetAsync(Guid configId, CancellationToken cancellationToken);

	/// <summary>Creates a scan configuration (<c>POST was/v2/configs</c>). Tenable creates it asynchronously, shortly after answering.</summary>
	/// <remarks>
	/// Tenable puts the tracking ID for <see cref="GetStatusAsync"/> only in the response's <c>Location</c> header, which this
	/// method does not return; the configuration's UUID is in the result.
	/// </remarks>
	/// <param name="request">The configuration.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The identifiers of the configuration being created.</returns>
	[Post("was/v2/configs")]
	Task<WasScanConfigReference> CreateAsync([Body] WasScanConfigRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Replaces a scan configuration, or creates it with the given UUID if it does not exist (<c>PUT was/v2/configs/{config_id}</c>).
	/// Tenable applies it asynchronously, shortly after answering.
	/// </summary>
	/// <remarks>The tracking ID for <see cref="GetStatusAsync"/> is only in the response's <c>Location</c> header, which this method does not return.</remarks>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="request">The configuration.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The identifiers of the configuration being updated or created.</returns>
	[Put("was/v2/configs/{configId}")]
	Task<WasScanConfigReference> UpsertAsync(Guid configId, [Body] WasScanConfigRequest request, CancellationToken cancellationToken);

	/// <summary>Moves a scan configuration to another folder (<c>PATCH was/v2/configs/{config_id}</c>).</summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="request">The folder name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the move.</returns>
	[Patch("was/v2/configs/{configId}")]
	Task MoveAsync(Guid configId, [Body] WasConfigMoveRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a scan configuration with its scan history and vulnerabilities (<c>DELETE was/v2/configs/{config_id}</c>).
	/// Refused while one of its scans is running.
	/// </summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the deletion.</returns>
	[Delete("was/v2/configs/{configId}")]
	Task DeleteAsync(Guid configId, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the progress of creating, updating or upserting a scan configuration
	/// (<c>GET was/v2/configs/{config_id}/status/{tracking_id}</c>).
	/// </summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="trackingId">The tracking UUID, from the <c>Location</c> header of the create or upsert response.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The progress.</returns>
	[Get("was/v2/configs/{configId}/status/{trackingId}")]
	Task<WasConfigTrackingStatus> GetStatusAsync(Guid configId, Guid trackingId, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a scan configuration in HOCON format, for the Web App Scanning Docker image in CI/CD mode
	/// (<c>GET api/v3/export/configs/{config_id}</c>).
	/// </summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The HOCON file; the caller reads and disposes it.</returns>
	[Get("api/v3/export/configs/{configId}")]
	Task<HttpContent> ExportForCiCdAsync(Guid configId, CancellationToken cancellationToken);

	/// <summary>
	/// Gets a scan configuration that re-tests a vulnerability (<c>GET api/v3/export/configs/remediation/{vuln_id}</c>). It is
	/// not created: send it to <see cref="CreateAsync"/> to create it.
	/// </summary>
	/// <param name="vulnId">The vulnerability UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The remediation scan configuration.</returns>
	[Get("api/v3/export/configs/remediation/{vulnId}")]
	Task<WasScanConfig> GetRemediationAsync(Guid vulnId, CancellationToken cancellationToken);
}
