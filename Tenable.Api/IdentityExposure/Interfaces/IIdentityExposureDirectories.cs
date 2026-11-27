using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The directories, the Active Directory domains Identity Exposure monitors (<c>api/directories</c>, <c>api/infrastructures/{infrastructureId}/directories</c>).</summary>
public interface IIdentityExposureDirectories
{
	/// <summary>Lists the directories of every infrastructure (<c>GET api/directories</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The directories.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/directories")]
	Task<IReadOnlyList<AdDirectory>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates directories, each with the connection details of its primary domain controller (<c>POST api/directories</c>).</summary>
	/// <param name="directories">The directories to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created directories.</returns>
	/// <remarks>Requires <c>create:directory</c>. In SaaS deployments, <see cref="DirectoryCreateRequest.RelayId"/> is required.</remarks>
	[Post("api/directories")]
	Task<IReadOnlyList<AdDirectory>> CreateAsync([Body] IReadOnlyList<DirectoryCreateRequest> directories, CancellationToken cancellationToken);

	/// <summary>Gets a directory (<c>GET api/directories/{id}</c>).</summary>
	/// <param name="id">The directory ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The directory.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/directories/{id}")]
	Task<AdDirectory> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Lists the directories of an infrastructure (<c>GET api/infrastructures/{infrastructureId}/directories</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The directories.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/infrastructures/{infrastructureId}/directories")]
	Task<IReadOnlyList<AdDirectory>> ListByInfrastructureAsync(int infrastructureId, CancellationToken cancellationToken);

	/// <summary>Gets a directory of an infrastructure (<c>GET api/infrastructures/{infrastructureId}/directories/{id}</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="id">The directory ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The directory.</returns>
	/// <remarks>Requires <c>read:directory</c>.</remarks>
	[Get("api/infrastructures/{infrastructureId}/directories/{id}")]
	Task<AdDirectory> GetByInfrastructureAsync(int infrastructureId, int id, CancellationToken cancellationToken);

	/// <summary>Changes a directory, including its domain controller connection (<c>PATCH api/infrastructures/{infrastructureId}/directories/{id}</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="id">The directory ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated directory.</returns>
	/// <remarks>Requires <c>edit:directory</c>.</remarks>
	[Patch("api/infrastructures/{infrastructureId}/directories/{id}")]
	Task<AdDirectory> UpdateAsync(int infrastructureId, int id, [Body] DirectoryUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a directory (<c>DELETE api/infrastructures/{infrastructureId}/directories/{id}</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="id">The directory ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the directory is deleted.</returns>
	/// <remarks>Requires <c>create:directory</c>. Deleting a domain also deletes its historical Active Directory data.</remarks>
	[Delete("api/infrastructures/{infrastructureId}/directories/{id}")]
	Task DeleteAsync(int infrastructureId, int id, CancellationToken cancellationToken);
}
