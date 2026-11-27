using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The reasons a checker flags an AD object as deviant (<c>api/reasons</c>, <c>.../reasons</c>).</summary>
/// <remarks>Requires the <c>ioe</c> license.</remarks>
public interface IIdentityExposureReasons
{
	/// <summary>Lists the reasons a checker can give in a security profile (<c>GET api/profiles/{profileId}/checkers/{checkerId}/reasons</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The reasons.</returns>
	/// <remarks>Requires <c>read:profile</c>, <c>read:infrastructure</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
	[Get("api/profiles/{profileId}/checkers/{checkerId}/reasons")]
	Task<IReadOnlyList<Reason>> ListByCheckerAsync(int profileId, int checkerId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the reasons of the deviances of an event
	/// (<c>GET api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/reasons</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="eventId">The event ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The reasons.</returns>
	/// <remarks>Requires <c>read:profile</c>, <c>read:infrastructure</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
	[Get("api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/reasons")]
	Task<IReadOnlyList<Reason>> ListByEventAsync(int profileId, int infrastructureId, int directoryId, long eventId, CancellationToken cancellationToken);

	/// <summary>Lists every reason (<c>GET api/reasons</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The reasons.</returns>
	[Get("api/reasons")]
	Task<IReadOnlyList<Reason>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets a reason (<c>GET api/reasons/{id}</c>).</summary>
	/// <param name="id">The reason ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The reason.</returns>
	[Get("api/reasons/{id}")]
	Task<Reason> GetAsync(int id, CancellationToken cancellationToken);
}
