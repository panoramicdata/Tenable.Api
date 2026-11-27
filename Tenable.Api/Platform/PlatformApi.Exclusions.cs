using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Scan exclusions: targets that scans skip, always or on a schedule.</summary>
	public IPlatformExclusions Exclusions => field ??= Client.For<IPlatformExclusions>();
}
