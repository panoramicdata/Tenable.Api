using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>Searches of the top attack paths and attack techniques (<c>api/v1/t1/apa/...</c>). Both only read.</summary>
public interface IExposureAttackPaths
{
	/// <summary>
	/// Searches the top attack paths leading to critical assets (<c>POST api/v1/t1/apa/top-attack-paths/search</c>, read-only).
	/// </summary>
	/// <remarks>
	/// Paths inherit their status from their techniques; resolved paths (done, chain prevented, accepted) are left out
	/// unless <see cref="AttackPathSearchOptions.ExcludeResolved"/> is <see langword="false"/>. Groups combine conditions
	/// with <c>AND</c> or <c>OR</c>.
	/// </remarks>
	/// <param name="options">Paging, sorting and summarization; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="AttackPathFilter"/> (sent as <c>{}</c>) matches every path.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of attack paths.</returns>
	[Post("api/v1/t1/apa/top-attack-paths/search")]
	Task<AttackPathSearchResult> SearchPathsAsync([Query] AttackPathSearchOptions? options, [Body] AttackPathFilter filter, CancellationToken cancellationToken);

	/// <summary>
	/// Searches the top attack techniques in your organization (<c>POST api/v1/t1/apa/top-attack-techniques/search</c>, read-only).
	/// </summary>
	/// <remarks>
	/// Resolved techniques are left out unless <see cref="AttackTechniqueSearchOptions.ExcludeResolved"/> is
	/// <see langword="false"/>. Groups combine conditions with <c>and</c> or <c>or</c>.
	/// </remarks>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="AttackPathFilter"/> (sent as <c>{}</c>) matches every technique.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of attack techniques.</returns>
	[Post("api/v1/t1/apa/top-attack-techniques/search")]
	Task<AttackTechniqueSearchResult> SearchTechniquesAsync([Query] AttackTechniqueSearchOptions? options, [Body] AttackPathFilter filter, CancellationToken cancellationToken);
}
