using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>The server status and properties: versions, licence and capabilities.</summary>
	public IPlatformServer Server => field ??= Client.For<IPlatformServer>();

	/// <summary>The activity log: what every user of the container did.</summary>
	public IPlatformActivityLog ActivityLog => field ??= Client.For<IPlatformActivityLog>();
}
