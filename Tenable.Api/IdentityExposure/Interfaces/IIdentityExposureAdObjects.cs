using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>
/// Active Directory objects: their latest state, their state at an event, their changes, and the objects a checker flags
/// as deviant (<c>api/ad-objects</c>, <c>.../ad-objects/...</c>).
/// </summary>
public interface IIdentityExposureAdObjects
{
	/// <summary>Lists the latest state of every AD object, including those out of scope (<c>GET api/ad-objects</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The first page of AD objects, with the link to the next.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/ad-objects")]
	Task<AdObjectPage> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets an AD object of a directory (<c>GET api/directories/{directoryId}/ad-objects/{id}</c>).</summary>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The AD object ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The AD object and its attributes.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/directories/{directoryId}/ad-objects/{id}")]
	Task<AdObject> GetAsync(int directoryId, int id, CancellationToken cancellationToken);

	/// <summary>
	/// Gets an AD object of a directory of an infrastructure
	/// (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/ad-objects/{id}</c>).
	/// </summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The AD object ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The AD object and its attributes.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/ad-objects/{id}")]
	Task<AdObject> GetByInfrastructureAsync(int infrastructureId, int directoryId, int id, CancellationToken cancellationToken);

	/// <summary>
	/// Gets an AD object as it was when an event occurred
	/// (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}</c>).
	/// </summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="eventId">The event ID.</param>
	/// <param name="id">The AD object ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The AD object as it was at the event.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}")]
	Task<AdObject> GetAtEventAsync(int infrastructureId, int directoryId, long eventId, int id, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the attribute changes to an AD object between an event and the event before it
	/// (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}/changes</c>).
	/// </summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="eventId">The event ID.</param>
	/// <param name="id">The AD object ID.</param>
	/// <param name="wantedValues">Only changes to these attributes (<c>wantedValues</c>, repeated); <see langword="null"/> for all.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The changed attributes.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/ad-objects/{id}/changes")]
	Task<IReadOnlyList<AdObjectChange>> ListChangesAsync(
		int infrastructureId,
		int directoryId,
		long eventId,
		int id,
		[Query(CollectionFormat.Multi)][AliasAs("wantedValues")] IReadOnlyList<string>? wantedValues,
		CancellationToken cancellationToken);

	/// <summary>
	/// Gets an AD object with the reasons a checker flags it as deviant in a security profile
	/// (<c>GET api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{id}</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="id">The AD object ID.</param>
	/// <param name="showIgnored">Whether to include ignored deviances (<c>showIgnored</c>); <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The AD object and its deviance reasons.</returns>
	/// <remarks>Requires the <c>ioe</c> license and <c>read:profile</c>, <c>read:infrastructure</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
	[Get("api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{id}")]
	Task<DeviantAdObject> GetByCheckerAsync(int profileId, int checkerId, int id, [AliasAs("showIgnored")] bool? showIgnored, CancellationToken cancellationToken);

	/// <summary>
	/// Searches the AD objects a checker flags as deviant in a security profile
	/// (<c>POST api/profiles/{profileId}/checkers/{checkerId}/ad-objects/search</c>, read-only).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="request">The expression, directories, reasons and dates to filter by.</param>
	/// <param name="options">The page to return; <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviant AD objects.</returns>
	/// <remarks>Requires the <c>ioe</c> license and <c>read:profile</c>, <c>read:infrastructure</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
	[Post("api/profiles/{profileId}/checkers/{checkerId}/ad-objects/search")]
	Task<IReadOnlyList<DeviantAdObject>> SearchByCheckerAsync(int profileId, int checkerId, [Body] AdObjectSearchRequest request, [Query] PageOptions? options, CancellationToken cancellationToken);
}
