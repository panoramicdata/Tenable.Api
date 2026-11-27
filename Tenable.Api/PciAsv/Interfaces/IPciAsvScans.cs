using Refit;
using Tenable.Api.PciAsv.Models;

namespace Tenable.Api.PciAsv.Interfaces;

/// <summary>PCI ASV scans (<c>pci-asv/scans/...</c>).</summary>
public interface IPciAsvScans
{
	/// <summary>Lists the PCI scans (<c>GET pci-asv/scans/list</c>).</summary>
	/// <remarks>
	/// Needs the Administrator [64] role or the <c>PCI.PCI_SCAN.READ</c> privilege, and access to the endpoint must be
	/// requested from Tenable support even with a PCI ASV licence.
	/// </remarks>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of scans.</returns>
	[Get("pci-asv/scans/list")]
	Task<PciScanList> ListAsync([Query] PciAsvListOptions? options, CancellationToken cancellationToken);
}
