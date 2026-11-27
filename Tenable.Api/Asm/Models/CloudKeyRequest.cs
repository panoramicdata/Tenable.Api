using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The name every ASM cloud key request carries.</summary>
public abstract class CloudKeyRequest
{
	/// <summary>The key name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
