using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Infrastructures: the Active Directory forests and the accounts Identity Exposure reads them with (<c>api/infrastructures</c>).</summary>
public interface IIdentityExposureInfrastructures
{
	/// <summary>Lists the infrastructures (<c>GET api/infrastructures</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The infrastructures.</returns>
	/// <remarks>Requires <c>read:infrastructure</c>.</remarks>
	[Get("api/infrastructures")]
	Task<IReadOnlyList<Infrastructure>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates infrastructures (<c>POST api/infrastructures</c>).</summary>
	/// <param name="infrastructures">The infrastructures, each with the account that reads it.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created infrastructures.</returns>
	/// <remarks>Requires <c>create:infrastructure</c>.</remarks>
	[Post("api/infrastructures")]
	Task<IReadOnlyList<Infrastructure>> CreateAsync([Body] IReadOnlyList<InfrastructureCreateRequest> infrastructures, CancellationToken cancellationToken);

	/// <summary>Gets an infrastructure (<c>GET api/infrastructures/{id}</c>).</summary>
	/// <param name="id">The infrastructure ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The infrastructure.</returns>
	/// <remarks>Requires <c>read:infrastructure</c>.</remarks>
	[Get("api/infrastructures/{id}")]
	Task<Infrastructure> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Changes an infrastructure or the account that reads it (<c>PATCH api/infrastructures/{id}</c>).</summary>
	/// <param name="id">The infrastructure ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated infrastructure, without its directories.</returns>
	/// <remarks>Requires <c>edit:infrastructure</c>.</remarks>
	[Patch("api/infrastructures/{id}")]
	Task<Infrastructure> UpdateAsync(int id, [Body] InfrastructureUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an infrastructure and all of its directories (<c>DELETE api/infrastructures/{id}</c>).</summary>
	/// <param name="id">The infrastructure ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the infrastructure is deleted.</returns>
	/// <remarks>Requires <c>create:infrastructure</c>.</remarks>
	[Delete("api/infrastructures/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);
}
