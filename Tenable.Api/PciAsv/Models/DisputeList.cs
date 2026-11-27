using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A page of the disputes of a PCI attestation.</summary>
public sealed class DisputeList : PciAsvPage
{
	/// <summary>The disputes (<c>disputes</c>).</summary>
	[JsonPropertyName("disputes")]
	public IReadOnlyList<Dispute> Disputes { get; init; } = [];
}
