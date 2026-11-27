using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Web application assets.</summary>
	public IWasApplications Applications => field ??= Client.For<IWasApplications>();
}
