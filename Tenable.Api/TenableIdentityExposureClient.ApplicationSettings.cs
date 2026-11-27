using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The application settings.</summary>
	public IIdentityExposureApplicationSettings ApplicationSettings => field ??= For<IIdentityExposureApplicationSettings>();
}
