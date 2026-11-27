using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Scan configurations.</summary>
	public IWasConfigs Configurations => field ??= Client.For<IWasConfigs>();
}
