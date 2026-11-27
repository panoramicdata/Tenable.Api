using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds a domain or keyword source (<c>POST source/add</c>).</summary>
public sealed class SourceAddRequest
{
	/// <summary>The domain name or keyword (<c>keyword</c>).</summary>
	[JsonPropertyName("keyword")]
	public required string Keyword { get; init; }
}
