using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>The container-wide scanner settings.</summary>
	public IPlatformScannerConfig ScannerConfig => field ??= Client.For<IPlatformScannerConfig>();
}
