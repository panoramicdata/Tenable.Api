using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The attack types (Indicators of Attack).</summary>
	public IIdentityExposureAttackTypes AttackTypes => field ??= For<IIdentityExposureAttackTypes>();
}
