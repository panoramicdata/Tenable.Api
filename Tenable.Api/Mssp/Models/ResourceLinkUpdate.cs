using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The result of setting a customer account's resource links.</summary>
public sealed class ResourceLinkUpdate
{
	/// <summary>The UUID of the account's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public Guid? ContainerUuid { get; init; }

	/// <summary>The outcome (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public ResourceLinkMessage? Message { get; init; }
}
