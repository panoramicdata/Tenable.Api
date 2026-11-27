namespace Tenable.Api.Mssp;

/// <summary>
/// The MSSP endpoint groups of <see cref="TenableCloudClient"/>, reached through
/// <see cref="TenableCloudClient.Mssp"/>. Each group is created on first use.
/// </summary>
public sealed partial class MsspApi
{
	internal MsspApi(TenableClientBase client) => Client = client;

	/// <summary>The client whose pipeline every group sends through.</summary>
	internal TenableClientBase Client { get; }
}
