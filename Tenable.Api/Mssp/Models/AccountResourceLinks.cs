using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The resource links of a customer account.</summary>
public sealed class AccountResourceLinks
{
	/// <summary>The UUID of the account's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public Guid? ContainerUuid { get; init; }

	/// <summary>The resource links (<c>resource_links</c>).</summary>
	[JsonPropertyName("resource_links")]
	public IReadOnlyList<ResourceLink> ResourceLinks { get; init; } = [];
}
