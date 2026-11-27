using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The options of a checker in a security profile (<c>api/profiles/{profileId}/checkers/{checkerId}/checker-options</c>).</summary>
/// <remarks>Requires the <c>ioe</c> license.</remarks>
public interface IIdentityExposureCheckerOptions
{
	/// <summary>Lists the options of a checker in a security profile (<c>GET api/profiles/{profileId}/checkers/{checkerId}/checker-options</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="staged">Applied or staged options (<c>staged</c>); <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The options.</returns>
	/// <remarks>Requires <c>read:profile</c>, <c>read:directory</c> and <c>read:checker</c>.</remarks>
	[Get("api/profiles/{profileId}/checkers/{checkerId}/checker-options")]
	Task<IReadOnlyList<CheckerOption>> ListAsync(int profileId, int checkerId, [AliasAs("staged")] OptionStage? staged, CancellationToken cancellationToken);

	/// <summary>Stages options for a checker in a security profile (<c>POST api/profiles/{profileId}/checkers/{checkerId}/checker-options</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="checkerId">The checker ID.</param>
	/// <param name="options">Every option to stage: each request replaces the checker's pending options.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The staged options.</returns>
	/// <remarks>
	/// The options stay pending until the profile's changes are committed (<see cref="IIdentityExposureProfiles.CommitAsync"/>).
	/// Values are checked against their value type, but code names and ranges are not validated. Requires
	/// <c>create:checker-option</c>, <c>edit:profile</c>, <c>read:directory</c> and <c>read:checker</c>.
	/// </remarks>
	[Post("api/profiles/{profileId}/checkers/{checkerId}/checker-options")]
	Task<IReadOnlyList<CheckerOption>> CreateAsync(int profileId, int checkerId, [Body] IReadOnlyList<ProfileOptionRequest> options, CancellationToken cancellationToken);
}
