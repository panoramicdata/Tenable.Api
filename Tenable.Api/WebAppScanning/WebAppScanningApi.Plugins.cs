using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Plugins.</summary>
	public IWasPlugins Plugins => field ??= Client.For<IWasPlugins>();
}
