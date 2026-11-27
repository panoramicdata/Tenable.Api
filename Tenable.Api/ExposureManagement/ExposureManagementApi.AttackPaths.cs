using Tenable.Api.ExposureManagement.Interfaces;

namespace Tenable.Api.ExposureManagement;

public sealed partial class ExposureManagementApi
{
	/// <summary>Searches of the top attack paths and attack techniques.</summary>
	public IExposureAttackPaths AttackPaths => field ??= Client.For<IExposureAttackPaths>();

	/// <summary>Exports of the top attack paths, the attack techniques and the MITRE ATT&amp;CK heatmap.</summary>
	public IExposureAttackPathExports AttackPathExports => field ??= Client.For<IExposureAttackPathExports>();
}
