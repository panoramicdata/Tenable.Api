using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The options of an attack type in a security profile (<c>api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options</c>).</summary>
/// <remarks>Requires the <c>ioa</c> or <c>ioaPreview</c> license.</remarks>
public interface IIdentityExposureAttackTypeOptions
{
	/// <summary>Lists the options of an attack type in a security profile (<c>GET api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="attackTypeId">The attack type ID.</param>
	/// <param name="staged">Applied or staged options (<c>staged</c>); <see langword="null"/> for Tenable's default.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The options.</returns>
	/// <remarks>Requires <c>read:profile</c>, <c>read:directory</c> and <c>read:attack-type</c>.</remarks>
	[Get("api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options")]
	Task<IReadOnlyList<AttackTypeOption>> ListAsync(int profileId, int attackTypeId, [AliasAs("staged")] OptionStage? staged, CancellationToken cancellationToken);

	/// <summary>
	/// Stages options for an attack type in a security profile
	/// (<c>POST api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options</c>).
	/// </summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="attackTypeId">The attack type ID.</param>
	/// <param name="options">The options to stage.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The staged options.</returns>
	/// <remarks>
	/// The options stay pending until the profile's changes are committed (<see cref="IIdentityExposureProfiles.CommitAsync"/>).
	/// Requires <c>create:attack-type-option</c>, <c>edit:profile</c>, <c>read:directory</c> and <c>read:attack-type</c>.
	/// </remarks>
	[Post("api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options")]
	Task<IReadOnlyList<AttackTypeOption>> CreateAsync(int profileId, int attackTypeId, [Body] IReadOnlyList<ProfileOptionRequest> options, CancellationToken cancellationToken);
}
