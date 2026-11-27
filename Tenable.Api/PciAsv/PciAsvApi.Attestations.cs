using Tenable.Api.PciAsv.Interfaces;

namespace Tenable.Api.PciAsv;

public sealed partial class PciAsvApi
{
	/// <summary>PCI attestations, their disputes, undisputed failures and assets.</summary>
	public IPciAsvAttestations Attestations => field ??= Client.For<IPciAsvAttestations>();
}
