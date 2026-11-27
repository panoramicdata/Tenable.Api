using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The current user's preferences (<c>api/preferences</c>).</summary>
public interface IIdentityExposurePreferences
{
	/// <summary>Gets the current user's preferences (<c>GET api/preferences</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The preferences.</returns>
	[Get("api/preferences")]
	Task<Preferences> GetAsync(CancellationToken cancellationToken);

	/// <summary>Changes the current user's preferences (<c>PATCH api/preferences</c>).</summary>
	/// <param name="request">The changes; <see langword="null"/> properties are left unchanged.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The preferences after the change.</returns>
	/// <remarks>Requires <c>edit:preference</c>.</remarks>
	[Patch("api/preferences")]
	Task<Preferences> UpdateAsync([Body] Preferences request, CancellationToken cancellationToken);
}
