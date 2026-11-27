using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates an Azure key with keyless authentication (<c>POST business/azure-keys/keyless</c>).</summary>
public class AzureKeylessKeyCreateRequest : CloudKeyRequest
{
	/// <summary>The Microsoft Entra tenant ID (<c>tenant_id</c>).</summary>
	[JsonPropertyName("tenant_id")]
	public required string TenantId { get; init; }

	/// <summary>The application (client) ID (<c>client_id</c>).</summary>
	[JsonPropertyName("client_id")]
	public required string ClientId { get; init; }
}
