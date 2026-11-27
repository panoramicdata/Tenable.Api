using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A child container linked to a user.</summary>
public sealed class ChildContainer
{
	/// <summary>The UUID of the parent account (<c>parent_uuid</c>).</summary>
	[JsonPropertyName("parent_uuid")]
	public Guid? ParentUuid { get; init; }

	/// <summary>The UUIDs of the linked child accounts (<c>account_uuids</c>).</summary>
	[JsonPropertyName("account_uuids")]
	public IReadOnlyList<string> AccountUuids { get; init; } = [];

	/// <summary>The UUID of the child container (<c>child_container_uuid</c>).</summary>
	[JsonPropertyName("child_container_uuid")]
	public string? ChildContainerUuid { get; init; }
}
