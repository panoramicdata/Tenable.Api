using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The options of attack types in security profiles.</summary>
	public IIdentityExposureAttackTypeOptions AttackTypeOptions => field ??= For<IIdentityExposureAttackTypeOptions>();
}
