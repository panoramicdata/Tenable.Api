using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The security scores of the directories (<c>api/profiles/{profileId}/scores</c>).</summary>
public interface IIdentityExposureScores
{
	/// <summary>Lists the security score of each directory for a security profile (<c>GET api/profiles/{profileId}/scores</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="options">Limits the calculation to some directories, checkers or reasons; <see langword="null"/> for all.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scores.</returns>
	/// <remarks>Requires the <c>ioe</c> license and <c>read:score</c>.</remarks>
	[Get("api/profiles/{profileId}/scores")]
	Task<IReadOnlyList<Score>> ListAsync(int profileId, [Query] ScoreOptions? options, CancellationToken cancellationToken);
}
