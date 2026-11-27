using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The current user's API key.</summary>
	public IIdentityExposureApiKey ApiKey => field ??= For<IIdentityExposureApiKey>();
}
