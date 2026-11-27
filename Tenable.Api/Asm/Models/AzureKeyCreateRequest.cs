using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates an Azure key from a client secret (<c>POST business/azure-keys</c>).</summary>
public sealed class AzureKeyCreateRequest : AzureKeylessKeyCreateRequest
{
	/// <summary>The client secret value (<c>client_secret</c>).</summary>
	[JsonPropertyName("client_secret")]
	public required string ClientSecret { get; init; }
}
