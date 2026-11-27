using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domain to send an activation code for (<c>POST mssp/domains/verifyDomain</c>).</summary>
public sealed class DomainVerificationRequest
{
	/// <summary>The UUID of the container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public required Guid ContainerUuid { get; init; }

	/// <summary>The domain; free and personal email domains are refused (<c>domain_name</c>).</summary>
	[JsonPropertyName("domain_name")]
	public required string DomainName { get; init; }

	/// <summary>The host name of the email address the code is sent to, typically its local part (<c>host_name</c>).</summary>
	[JsonPropertyName("host_name")]
	public required string HostName { get; init; }

	/// <summary>Whether this resends an earlier code (<c>is_resend</c>).</summary>
	[JsonPropertyName("is_resend")]
	public bool? IsResend { get; init; }
}
