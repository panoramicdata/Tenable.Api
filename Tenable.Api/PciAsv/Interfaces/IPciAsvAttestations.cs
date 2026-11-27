using Refit;
using Tenable.Api.PciAsv.Models;

namespace Tenable.Api.PciAsv.Interfaces;

/// <summary>PCI ASV attestations, their disputes, undisputed failures and assets (<c>pci-asv/attestations/...</c>).</summary>
/// <remarks>
/// Every operation needs the Administrator [64] role or the <c>PCI.ATTESTATION.READ</c> privilege, and access to these
/// endpoints must be requested from Tenable support even with a PCI ASV licence.
/// </remarks>
public interface IPciAsvAttestations
{
	/// <summary>Lists the PCI attestations (<c>GET pci-asv/attestations/list</c>).</summary>
	/// <param name="options">Status filters, paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of attestations.</returns>
	[Get("pci-asv/attestations/list")]
	Task<AttestationList> ListAsync([Query] AttestationListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets the details of a PCI attestation (<c>GET pci-asv/attestations/details/{attestation_uuid}</c>).</summary>
	/// <param name="attestationUuid">The attestation UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The attestation.</returns>
	[Get("pci-asv/attestations/details/{attestationUuid}")]
	Task<Attestation> GetAsync(Guid attestationUuid, CancellationToken cancellationToken);

	/// <summary>Lists the disputes of a PCI attestation (<c>GET pci-asv/attestations/details/{attestation_uuid}/disputes</c>).</summary>
	/// <param name="attestationUuid">The attestation UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of disputes.</returns>
	[Get("pci-asv/attestations/details/{attestationUuid}/disputes")]
	Task<DisputeList> ListDisputesAsync(Guid attestationUuid, [Query] PciAsvListOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the undisputed failures of a PCI attestation (<c>GET pci-asv/attestations/{attestation_uuid}/failures/undisputed/list</c>).
	/// </summary>
	/// <param name="attestationUuid">The attestation UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of failures.</returns>
	[Get("pci-asv/attestations/{attestationUuid}/failures/undisputed/list")]
	Task<UndisputedFailureList> ListUndisputedFailuresAsync(Guid attestationUuid, [Query] PciAsvListOptions? options, CancellationToken cancellationToken);

	/// <summary>Lists the assets attested in a PCI attestation (<c>GET pci-asv/attestations/{attestation_uuid}/assets/list</c>).</summary>
	/// <param name="attestationUuid">The attestation UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of assets.</returns>
	[Get("pci-asv/attestations/{attestationUuid}/assets/list")]
	Task<AttestationAssetList> ListAssetsAsync(Guid attestationUuid, [Query] PciAsvListOptions? options, CancellationToken cancellationToken);
}
