using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds a top-level domain source (<c>POST source/tld/add</c>).</summary>
public sealed class TldSourceAddRequest
{
	/// <summary>The top-level domain (<c>tld</c>), such as <c>com</c>.</summary>
	[JsonPropertyName("tld")]
	public required string Tld { get; init; }
}
