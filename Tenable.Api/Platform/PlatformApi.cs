namespace Tenable.Api.Platform;

/// <summary>
/// The Platform and Settings endpoint groups of <see cref="TenableCloudClient"/>, reached through
/// <see cref="TenableCloudClient.Platform"/>. Each group is created on first use.
/// </summary>
public sealed partial class PlatformApi
{
	internal PlatformApi(TenableClientBase client) => Client = client;

	/// <summary>The client whose pipeline every group sends through.</summary>
	internal TenableClientBase Client { get; }
}
