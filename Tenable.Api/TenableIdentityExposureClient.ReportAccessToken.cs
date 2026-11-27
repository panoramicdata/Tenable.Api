using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The token reporting tools read reports with.</summary>
	public IIdentityExposureReportAccessToken ReportAccessToken => field ??= For<IIdentityExposureReportAccessToken>();
}
