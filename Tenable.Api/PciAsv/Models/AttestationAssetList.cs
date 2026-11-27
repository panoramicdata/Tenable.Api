using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A page of the assets of a PCI attestation.</summary>
public sealed class AttestationAssetList : PciAsvPage
{
	/// <summary>The assets (<c>assets</c>).</summary>
	[JsonPropertyName("assets")]
	public IReadOnlyList<AttestationAsset> Assets { get; init; } = [];
}
