using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Vulnerabilities and their attachments.</summary>
	public IWasVulnerabilities Vulnerabilities => field ??= Client.For<IWasVulnerabilities>();
}
