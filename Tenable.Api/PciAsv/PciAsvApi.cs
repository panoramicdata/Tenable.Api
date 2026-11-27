namespace Tenable.Api.PciAsv;

/// <summary>
/// The PCI ASV endpoint groups of <see cref="TenableCloudClient"/>, reached through
/// <see cref="TenableCloudClient.PciAsv"/>. Each group is created on first use.
/// </summary>
public sealed partial class PciAsvApi
{
	internal PciAsvApi(TenableClientBase client) => Client = client;

	/// <summary>The client whose pipeline every group sends through.</summary>
	internal TenableClientBase Client { get; }
}
