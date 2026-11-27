using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Alerts raised by deviances, and marking them read or archived (<c>api/alerts</c>, <c>api/profiles/{profileId}/alerts</c>).</summary>
/// <remarks>Every operation requires <c>read:profile</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
public interface IIdentityExposureAlerts
{
	/// <summary>Lists the alerts of a security profile (<c>GET api/profiles/{profileId}/alerts</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="options">Paging and read/archived filters; <see langword="null"/> for Tenable's defaults (unarchived alerts).</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The alerts.</returns>
	[Get("api/profiles/{profileId}/alerts")]
	Task<IReadOnlyList<Alert>> ListAsync(int profileId, [Query] AlertListOptions? options, CancellationToken cancellationToken);

	/// <summary>Marks every alert of a security profile read or archived (<c>PATCH api/profiles/{profileId}/alerts</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="request">The read and archived states to set.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the alerts are updated.</returns>
	[Patch("api/profiles/{profileId}/alerts")]
	Task UpdateAllAsync(int profileId, [Body] AlertUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets an alert (<c>GET api/alerts/{id}</c>).</summary>
	/// <param name="id">The alert ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The alert.</returns>
	[Get("api/alerts/{id}")]
	Task<Alert> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Marks an alert read or archived (<c>PATCH api/alerts/{id}</c>).</summary>
	/// <param name="id">The alert ID.</param>
	/// <param name="request">The read and archived states to set.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated alert.</returns>
	[Patch("api/alerts/{id}")]
	Task<Alert> UpdateAsync(int id, [Body] AlertUpdateRequest request, CancellationToken cancellationToken);
}
