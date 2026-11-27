using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The attack types, the Indicators of Attack (IoAs) Identity Exposure evaluates (<c>api/attack-types</c>).</summary>
public interface IIdentityExposureAttackTypes
{
	/// <summary>Lists the attack types (<c>GET api/attack-types</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The attack types.</returns>
	/// <remarks>Requires the <c>ioa</c> or <c>ioaPreview</c> license and <c>read:attack-type</c>.</remarks>
	[Get("api/attack-types")]
	Task<IReadOnlyList<AttackType>> ListAsync(CancellationToken cancellationToken);
}
