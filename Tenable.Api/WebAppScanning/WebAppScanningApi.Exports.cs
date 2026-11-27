using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Exports of findings.</summary>
	public IWasExports Exports => field ??= Client.For<IWasExports>();
}
