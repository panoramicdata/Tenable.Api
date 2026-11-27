namespace Tenable.Api.ExposureManagement;

/// <summary>
/// The Exposure Management endpoint groups of <see cref="TenableCloudClient"/>, reached through
/// <see cref="TenableCloudClient.ExposureManagement"/>. Each group is created on first use.
/// </summary>
public sealed partial class ExposureManagementApi
{
	internal ExposureManagementApi(TenableClientBase client) => Client = client;

	/// <summary>The client whose pipeline every group sends through.</summary>
	internal TenableClientBase Client { get; }
}
