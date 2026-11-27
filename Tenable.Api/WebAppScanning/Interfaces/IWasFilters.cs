using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>The fields, operators and values each Web App Scanning search can filter on (<c>.../filters</c>).</summary>
public interface IWasFilters
{
	/// <summary>Lists the scan configuration filters (<c>GET was/v2/configs/filters</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("was/v2/configs/filters")]
	Task<WasFilterList> ListConfigFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Lists the scan filters of a scan configuration (<c>GET was/v2/configs/{config_id}/scans/filters</c>).</summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("was/v2/configs/{configId}/scans/filters")]
	Task<WasFilterList> ListScanFiltersAsync(Guid configId, CancellationToken cancellationToken);

	/// <summary>Lists the user-defined template filters (<c>GET was/v2/user-templates/filters</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("was/v2/user-templates/filters")]
	Task<WasFilterList> ListUserTemplateFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Lists the vulnerability filters (<c>GET was/v2/vulnerabilities/filters</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("was/v2/vulnerabilities/filters")]
	Task<WasFilterList> ListVulnerabilityFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Lists the vulnerability filters of a scan (<c>GET was/v2/scans/{scan_id}/vulnerabilities/filters</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("was/v2/scans/{scanId}/vulnerabilities/filters")]
	Task<WasFilterList> ListScanVulnerabilityFiltersAsync(Guid scanId, CancellationToken cancellationToken);
}
