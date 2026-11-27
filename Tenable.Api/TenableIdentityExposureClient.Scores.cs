using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The security scores of the directories.</summary>
	public IIdentityExposureScores Scores => field ??= For<IIdentityExposureScores>();
}
