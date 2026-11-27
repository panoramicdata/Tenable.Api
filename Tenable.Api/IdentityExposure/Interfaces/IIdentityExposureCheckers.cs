using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The checkers, the Indicators of Exposure (IoEs) Identity Exposure evaluates (<c>api/checkers</c>).</summary>
/// <remarks>Requires the <c>ioe</c> license and <c>read:checker</c>.</remarks>
public interface IIdentityExposureCheckers
{
	/// <summary>Lists the checkers (<c>GET api/checkers</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The checkers.</returns>
	[Get("api/checkers")]
	Task<IReadOnlyList<Checker>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets a checker (<c>GET api/checkers/{id}</c>).</summary>
	/// <param name="id">The checker ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The checker.</returns>
	[Get("api/checkers/{id}")]
	Task<Checker> GetAsync(int id, CancellationToken cancellationToken);
}
