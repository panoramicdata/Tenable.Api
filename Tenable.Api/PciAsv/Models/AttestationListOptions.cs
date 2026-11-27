using Refit;

namespace Tenable.Api.PciAsv.Models;

/// <summary>Optional query parameters of <c>GET pci-asv/attestations/list</c>.</summary>
public sealed class AttestationListOptions : PciAsvListOptions
{
	/// <summary>Only attestations in these statuses, sent as one <c>status_type</c> parameter each (<c>status_type</c>).</summary>
	[AliasAs("status_type")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<AttestationStatusType>? StatusTypes { get; init; }
}
