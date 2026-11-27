using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The account lockout policy (<c>api/lockout-policy</c>).</summary>
public interface IIdentityExposureLockoutPolicy
{
	/// <summary>Gets the account lockout policy (<c>GET api/lockout-policy</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The policy.</returns>
	/// <remarks>Requires <c>read:lockout-policy</c>.</remarks>
	[Get("api/lockout-policy")]
	Task<LockoutPolicy> GetAsync(CancellationToken cancellationToken);

	/// <summary>Changes the account lockout policy (<c>PATCH api/lockout-policy</c>).</summary>
	/// <param name="request">The changes; <see langword="null"/> properties are left unchanged.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the policy is saved.</returns>
	/// <remarks>Requires <c>edit:lockout-policy</c>.</remarks>
	[Patch("api/lockout-policy")]
	Task UpdateAsync([Body] LockoutPolicy request, CancellationToken cancellationToken);
}
