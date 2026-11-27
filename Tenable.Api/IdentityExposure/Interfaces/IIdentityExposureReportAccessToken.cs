using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The token that reporting tools read Identity Exposure reports with (<c>api/report-access-token</c>).</summary>
public interface IIdentityExposureReportAccessToken
{
	/// <summary>Gets the report access token (<c>GET api/report-access-token</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The token. It is a credential: never log it.</returns>
	/// <remarks>Requires <c>read:report</c>.</remarks>
	[Get("api/report-access-token")]
	Task<ReportAccessToken> GetAsync(CancellationToken cancellationToken);

	/// <summary>Replaces the report access token with a new one (<c>POST api/report-access-token/refresh</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new token, or <see langword="null"/> when the instance answers 204 with no body.</returns>
	/// <remarks>
	/// The previous token stops working. The definition documents a 204 response that nonetheless carries the new token,
	/// so both a body and an empty response are accepted.
	/// </remarks>
	[Post("api/report-access-token/refresh")]
	Task<ReportAccessToken?> RefreshAsync(CancellationToken cancellationToken);
}
