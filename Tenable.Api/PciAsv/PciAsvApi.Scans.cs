using Tenable.Api.PciAsv.Interfaces;

namespace Tenable.Api.PciAsv;

public sealed partial class PciAsvApi
{
	/// <summary>PCI scans.</summary>
	public IPciAsvScans Scans => field ??= Client.For<IPciAsvScans>();
}
