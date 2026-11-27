using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The categories that group the checkers.</summary>
	public IIdentityExposureCategories Categories => field ??= For<IIdentityExposureCategories>();
}
