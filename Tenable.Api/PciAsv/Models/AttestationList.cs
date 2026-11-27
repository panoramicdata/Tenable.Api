using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A page of PCI attestations.</summary>
public sealed class AttestationList : PciAsvPage
{
	/// <summary>The attestations (<c>attestations</c>).</summary>
	[JsonPropertyName("attestations")]
	public IReadOnlyList<Attestation> Attestations { get; init; } = [];
}
