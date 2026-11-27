using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A page of the undisputed failures of a PCI attestation.</summary>
public sealed class UndisputedFailureList : PciAsvPage
{
	/// <summary>The failures (<c>failures</c>).</summary>
	[JsonPropertyName("failures")]
	public IReadOnlyList<UndisputedFailure> Failures { get; init; } = [];
}
