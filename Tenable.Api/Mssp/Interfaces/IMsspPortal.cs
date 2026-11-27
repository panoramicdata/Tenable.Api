using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>
/// The MSSP Portal's own information: dashboard widgets, account filters, licence usage and partner details
/// (<c>mssp/dashboard</c>, <c>filters/mssp/accounts</c>, <c>mssp/license</c>, <c>mssp/partner/details</c>). Every
/// operation needs the Basic [16] role.
/// </summary>
public interface IMsspPortal
{
	/// <summary>Gets the data of a dashboard widget (<c>GET mssp/dashboard</c>).</summary>
	/// <param name="widget">The widget.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The widget's data; only the requested widget's property is set.</returns>
	[Get("mssp/dashboard")]
	Task<DashboardWidgetData> GetDashboardWidgetAsync([AliasAs("widget")] DashboardWidget widget, CancellationToken cancellationToken);

	/// <summary>Lists the filters and wildcard fields <see cref="IMsspAccounts.ListAsync"/> supports (<c>GET filters/mssp/accounts</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("filters/mssp/accounts")]
	Task<AccountFilters> ListAccountFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Gets the licence usage of the account the API keys belong to (<c>GET mssp/license</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The licence usage.</returns>
	[Get("mssp/license")]
	Task<MsspLicense> GetLicenseAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Gets the partner details, distributors and distributable products of the account the API keys belong to
	/// (<c>GET mssp/partner/details</c>).
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The partner details.</returns>
	[Get("mssp/partner/details")]
	Task<MsspPartnerDetails> GetPartnerDetailsAsync(CancellationToken cancellationToken);
}
