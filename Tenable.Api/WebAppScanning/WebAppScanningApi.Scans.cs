using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Scans, their notes, vulnerabilities and reports, and scan imports.</summary>
	public IWasScans Scans => field ??= Client.For<IWasScans>();
}
