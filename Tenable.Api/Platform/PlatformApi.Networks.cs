using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Networks, which keep the assets of separate environments apart, and their scanners.</summary>
	public IPlatformNetworks Networks => field ??= Client.For<IPlatformNetworks>();
}
