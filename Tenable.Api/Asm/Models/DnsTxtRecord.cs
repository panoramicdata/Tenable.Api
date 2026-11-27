using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A DNS TXT record ASM found.</summary>
public sealed class DnsTxtRecord
{
	/// <summary>The record ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The hostname (<c>hostname</c>).</summary>
	[JsonPropertyName("hostname")]
	public string? Hostname { get; init; }

	/// <summary>The record value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }
}
