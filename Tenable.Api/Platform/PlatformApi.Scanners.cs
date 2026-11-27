using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Scanners: listing, details, linking keys and running scans.</summary>
	public IPlatformScanners Scanners => field ??= Client.For<IPlatformScanners>();

	/// <summary>The container-wide scanner settings.</summary>
	public IPlatformScannerConfig ScannerConfig => field ??= Client.For<IPlatformScannerConfig>();

	/// <summary>Scanner groups, which spread scans across their scanners.</summary>
	public IPlatformScannerGroups ScannerGroups => field ??= Client.For<IPlatformScannerGroups>();

	/// <summary>Assigning scanners to scanner profiles in bulk.</summary>
	public IPlatformScannerProfiles ScannerProfiles => field ??= Client.For<IPlatformScannerProfiles>();

	/// <summary>Instructions for scanners: linking, scan control and directives.</summary>
	public IPlatformScannerTasks ScannerTasks => field ??= Client.For<IPlatformScannerTasks>();
}
