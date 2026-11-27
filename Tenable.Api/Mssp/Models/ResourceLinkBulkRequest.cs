using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>Resource links to add to several customer accounts (<c>POST mssp/resourcelink/addBulk</c>).</summary>
public sealed class ResourceLinkBulkRequest
{
	/// <summary>The UUID of the parent container (<c>parent_container_uuid</c>).</summary>
	[JsonPropertyName("parent_container_uuid")]
	public Guid? ParentContainerUuid { get; init; }

	/// <summary>The UUIDs of the child containers (<c>container_uuid_list</c>).</summary>
	[JsonPropertyName("container_uuid_list")]
	public required IReadOnlyList<string> ContainerUuids { get; init; }

	/// <summary>The links to add or update (<c>resource_links</c>).</summary>
	[JsonPropertyName("resource_links")]
	public required IReadOnlyList<ResourceLink> ResourceLinks { get; init; }
}
