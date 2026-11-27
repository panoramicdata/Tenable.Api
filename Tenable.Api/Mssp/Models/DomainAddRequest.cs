using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domain to add to a container (<c>POST mssp/domains</c>).</summary>
public sealed class DomainAddRequest
{
	/// <summary>The UUID of the container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public required Guid ContainerUuid { get; init; }

	/// <summary>The domain; free and personal email domains are refused (<c>domain_name</c>).</summary>
	[JsonPropertyName("domain_name")]
	public required string DomainName { get; init; }

	/// <summary>The activation code sent by <c>POST mssp/domains/verifyDomain</c> (<c>activation_code</c>).</summary>
	[JsonPropertyName("activation_code")]
	public required string ActivationCode { get; init; }
}
