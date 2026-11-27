namespace Tenable.Api.WebAppScanning;

/// <summary>
/// The Web App Scanning endpoint groups of <see cref="TenableCloudClient"/>, reached through
/// <see cref="TenableCloudClient.WebAppScanning"/>. Each group is created on first use.
/// </summary>
public sealed partial class WebAppScanningApi
{
	internal WebAppScanningApi(TenableClientBase client) => Client = client;

	/// <summary>The client whose pipeline every group sends through.</summary>
	internal TenableClientBase Client { get; }
}
