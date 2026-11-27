using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Which attack types are enabled on which directories.</summary>
	public IIdentityExposureAttackTypeConfiguration AttackTypeConfiguration => field ??= For<IIdentityExposureAttackTypeConfiguration>();
}
