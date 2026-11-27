using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>
/// Deviances: the AD objects that do not comply with a checker. Lists, searches, CSV export, and ignoring deviances until a
/// date.
/// </summary>
/// <remarks>
/// Requires the <c>ioe</c> license. Every operation requires <c>read:profile</c>, <c>read:infrastructure</c>,
/// <c>read:directory</c> and <c>read:checker</c>, including those that change when deviances are ignored. The searches are
/// POSTs that only read, so a read-only client sends them.
/// </remarks>
public interface IIdentityExposureDeviances
{
	/// <summary>Lists the deviances created or resolved since an event (<c>GET api/deviances/changed</c>).</summary>
	/// <param name="options">The cursor and page size; <see langword="null"/> for the first page of 1000.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of deviances, with the link to the next.</returns>
	[Get("api/deviances/changed")]
	Task<ChangedDeviancePage> ListChangedAsync([Query] ChangedDevianceOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a deviance of a directory (<c>GET api/directories/{directoryId}/deviances/{id}</c>).</summary>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The deviance ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviance.</returns>
	[Get("api/directories/{directoryId}/deviances/{id}")]
	Task<Deviance> GetAsync(int directoryId, int id, CancellationToken cancellationToken);

	/// <summary>
	/// Exports as CSV the AD objects with deviances for a checker in a security profile
	/// (<c>GET api/export/profiles/{profileId}/checkers/{checkerId}</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="options">The language and extra parameters; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The semicolon-separated CSV file; dispose it when read.</returns>
	[Get("api/export/profiles/{profileId}/checkers/{checkerId}")]
	Task<HttpContent> ExportByCheckerAsync(int profileId, int checkerId, [Query] DevianceExportOptions? options, CancellationToken cancellationToken);

	/// <summary>Lists the deviances of a directory (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="options">Paging and the resolved filter; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviances.</returns>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances")]
	Task<IReadOnlyList<Deviance>> ListAsync(int infrastructureId, int directoryId, [Query] DevianceListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a deviance of a directory of an infrastructure (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The deviance ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviance.</returns>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}")]
	Task<Deviance> GetByInfrastructureAsync(int infrastructureId, int directoryId, int id, CancellationToken cancellationToken);

	/// <summary>
	/// Sets until when a deviance is ignored, which hides it without resolving it
	/// (<c>PATCH api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}</c>).
	/// </summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The deviance ID.</param>
	/// <param name="request">The date until which to ignore it.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated deviance.</returns>
	[Patch("api/infrastructures/{infrastructureId}/directories/{directoryId}/deviances/{id}")]
	Task<Deviance> UpdateAsync(int infrastructureId, int directoryId, int id, [Body] DevianceUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Searches the deviances a checker found on an AD object in a security profile
	/// (<c>POST api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances</c>, read-only).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="adObjectId">The AD object ID.</param>
	/// <param name="request">The dates and whether to include ignored deviances.</param>
	/// <param name="options">The page to return; <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviances.</returns>
	[Post("api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances")]
	Task<IReadOnlyList<Deviance>> SearchByAdObjectAsync(int profileId, int checkerId, int adObjectId, [Body] DevianceAdObjectSearchRequest request, [Query] PageOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Sets until when the deviances a checker found on an AD object are ignored
	/// (<c>PATCH api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="adObjectId">The AD object ID.</param>
	/// <param name="request">The date until which to ignore them; <see langword="null"/> stops ignoring them.</param>
	/// <param name="options">Limits the update to some reasons and dates; <see langword="null"/> for every deviance.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the deviances are updated.</returns>
	[Patch("api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances")]
	Task IgnoreByAdObjectAsync(int profileId, int checkerId, int adObjectId, [Body] DeviancesIgnoreRequest request, [Query] DevianceRangeOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Searches the deviances a checker found in a security profile
	/// (<c>POST api/profiles/{profileId}/checkers/{checkerId}/deviances</c>, read-only).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="request">The query expression; an empty expression applies no filter.</param>
	/// <param name="options">Paging by page or by the last deviance seen; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviances.</returns>
	[Post("api/profiles/{profileId}/checkers/{checkerId}/deviances")]
	Task<IReadOnlyList<Deviance>> SearchByCheckerAsync(int profileId, int checkerId, [Body] DevianceCheckerSearchRequest request, [Query] DeviancePageOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Sets until when the deviances a checker found in a security profile are ignored
	/// (<c>PATCH api/profiles/{profileId}/checkers/{checkerId}/deviances</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="request">The date until which to ignore them; <see langword="null"/> stops ignoring them.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the deviances are updated.</returns>
	/// <remarks>
	/// The definition also lists <c>profileId</c> and <c>checkerId</c> as required query parameters, repeating the path;
	/// they are sent only in the path.
	/// </remarks>
	[Patch("api/profiles/{profileId}/checkers/{checkerId}/deviances")]
	Task IgnoreByCheckerAsync(int profileId, int checkerId, [Body] DeviancesIgnoreRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the deviances a checker found in a directory for a security profile
	/// (<c>GET api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/checkers/{checkerId}/deviances</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="options">The page to return; <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviances.</returns>
	[Get("api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/checkers/{checkerId}/deviances")]
	Task<IReadOnlyList<Deviance>> ListByCheckerAsync(int profileId, int infrastructureId, int directoryId, int checkerId, [Query] PageOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Searches the deviances of an event in a security profile and directory
	/// (<c>POST api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/deviances</c>, read-only).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="eventId">The event ID.</param>
	/// <param name="request">The checkers and reasons to include.</param>
	/// <param name="options">The page to return; <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deviances.</returns>
	[Post("api/profiles/{profileId}/infrastructures/{infrastructureId}/directories/{directoryId}/events/{eventId}/deviances")]
	Task<IReadOnlyList<Deviance>> SearchByEventAsync(int profileId, int infrastructureId, int directoryId, long eventId, [Body] DevianceEventSearchRequest request, [Query] PageOptions? options, CancellationToken cancellationToken);
}
