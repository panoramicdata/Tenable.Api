using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Which attack types are enabled on which directories (<c>api/attack-type-configuration</c>).</summary>
/// <remarks>Requires the <c>ioa</c> or <c>ioaPreview</c> license.</remarks>
public interface IIdentityExposureAttackTypeConfiguration
{
	/// <summary>Gets the attack types enabled on each directory (<c>GET api/attack-type-configuration</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The configuration.</returns>
	[Get("api/attack-type-configuration")]
	Task<AttackTypeConfiguration> GetAsync(CancellationToken cancellationToken);

	/// <summary>Sets the attack types enabled on each directory (<c>PATCH api/attack-type-configuration</c>).</summary>
	/// <param name="request">Every attack type and directory pair to enable; pairs left out are disabled.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the configuration is saved.</returns>
	/// <remarks>Requires <c>read:directory</c> and <c>read:attack-type</c>.</remarks>
	[Patch("api/attack-type-configuration")]
	Task UpdateAsync([Body] AttackTypeConfigurationUpdateRequest request, CancellationToken cancellationToken);
}
