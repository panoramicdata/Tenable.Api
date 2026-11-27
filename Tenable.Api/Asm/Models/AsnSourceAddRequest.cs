using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds an autonomous system source (<c>POST source/asn/add</c>).</summary>
public sealed class AsnSourceAddRequest
{
	/// <summary>The AS number (<c>asn</c>).</summary>
	[JsonPropertyName("asn")]
	public required long Asn { get; init; }
}
