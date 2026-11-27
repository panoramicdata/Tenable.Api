using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Security profiles, and committing or discarding their staged option changes (<c>api/profiles</c>).</summary>
public interface IIdentityExposureProfiles
{
	/// <summary>Lists the security profiles (<c>GET api/profiles</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The profiles.</returns>
	/// <remarks>Requires <c>read:profile</c>.</remarks>
	[Get("api/profiles")]
	Task<IReadOnlyList<Profile>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates security profiles (<c>POST api/profiles</c>).</summary>
	/// <param name="profiles">The profiles to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created profiles.</returns>
	/// <remarks>Requires <c>create:profile</c>. The number of profiles is limited: past it, Tenable answers 400 <c>MAX_ENTITY_COUNT_REACHED</c>.</remarks>
	[Post("api/profiles")]
	Task<IReadOnlyList<Profile>> CreateAsync([Body] IReadOnlyList<ProfileCreateRequest> profiles, CancellationToken cancellationToken);

	/// <summary>Gets a security profile (<c>GET api/profiles/{id}</c>).</summary>
	/// <param name="id">The profile ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The profile.</returns>
	/// <remarks>Requires <c>read:profile</c>.</remarks>
	[Get("api/profiles/{id}")]
	Task<Profile> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Changes a security profile (<c>PATCH api/profiles/{id}</c>).</summary>
	/// <param name="id">The profile ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated profile.</returns>
	/// <remarks>Requires <c>edit:profile</c>. The default <c>Tenable</c> profile cannot be changed.</remarks>
	[Patch("api/profiles/{id}")]
	Task<Profile> UpdateAsync(int id, [Body] ProfileUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a security profile (<c>DELETE api/profiles/{id}</c>).</summary>
	/// <param name="id">The profile ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the profile is deleted.</returns>
	/// <remarks>Requires <c>create:profile</c>. The default <c>Tenable</c> profile cannot be deleted.</remarks>
	[Delete("api/profiles/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Applies a profile's staged checker and attack type options (<c>POST api/profiles/{id}/commit</c>).</summary>
	/// <param name="id">The profile ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the changes are committed.</returns>
	/// <remarks>
	/// Requires <c>edit:profile</c>. <b>Caution:</b> applying a customization erases the profile's analysis data and starts
	/// a complete analysis of the monitored Active Directory, which can take some time.
	/// </remarks>
	[Post("api/profiles/{id}/commit")]
	Task CommitAsync(int id, CancellationToken cancellationToken);

	/// <summary>Discards a profile's staged checker and attack type options (<c>POST api/profiles/{id}/unstage</c>).</summary>
	/// <param name="id">The profile ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the changes are discarded.</returns>
	/// <remarks>Requires <c>edit:profile</c>.</remarks>
	[Post("api/profiles/{id}/unstage")]
	Task UnstageAsync(int id, CancellationToken cancellationToken);

	/// <summary>Creates a security profile as a copy of another (<c>POST api/profiles/from/{fromId}</c>).</summary>
	/// <param name="fromId">The ID of the profile to copy.</param>
	/// <param name="request">The name and directories of the copy.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created profile.</returns>
	/// <remarks>Requires <c>create:profile</c>.</remarks>
	[Post("api/profiles/from/{fromId}")]
	Task<Profile> CopyAsync(int fromId, [Body] ProfileCreateRequest request, CancellationToken cancellationToken);
}
