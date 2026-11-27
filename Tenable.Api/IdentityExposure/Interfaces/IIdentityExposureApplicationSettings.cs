using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The application settings: registration, activity logs, SMTP and defaults for new users (<c>api/application-settings</c>).</summary>
public interface IIdentityExposureApplicationSettings
{
	/// <summary>Gets the application settings (<c>GET api/application-settings</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings, which can include the SMTP password and Office 365 secret.</returns>
	/// <remarks>Requires <c>read:application-setting</c>.</remarks>
	[Get("api/application-settings")]
	Task<ApplicationSettings> GetAsync(CancellationToken cancellationToken);

	/// <summary>Changes the application settings (<c>PATCH api/application-settings</c>).</summary>
	/// <param name="request">The settings to change; <see langword="null"/> properties are left unchanged.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings after the change.</returns>
	/// <remarks>Requires <c>edit:application-setting</c>, and <c>edit:role</c> to change the default roles.</remarks>
	[Patch("api/application-settings")]
	Task<ApplicationSettings> UpdateAsync([Body] ApplicationSettingsUpdateRequest request, CancellationToken cancellationToken);
}
