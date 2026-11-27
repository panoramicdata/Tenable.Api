using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Managed credentials, which scans use to sign in to targets.</summary>
	public IPlatformCredentials Credentials => field ??= Client.For<IPlatformCredentials>();
}
