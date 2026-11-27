using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The identity ASM uses for keyless Azure keys (<c>GET business/azure-keys/identity-id</c>).</summary>
public sealed class AzureIdentity
{
	/// <summary>The subject identifier to trust in Azure (<c>identity_id</c>).</summary>
	[JsonPropertyName("identity_id")]
	public string? IdentityId { get; init; }
}
