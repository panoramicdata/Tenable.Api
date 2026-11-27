using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// An agent group. Getting one group adds its <see cref="Agents"/>; renaming one returns the fields of
/// <see cref="Created"/> to <see cref="ModifiedInSeconds"/>.
/// </summary>
public sealed class AgentGroup
{
	/// <summary>The group ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The group UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>When the group was created (<c>creation_date</c>, epoch seconds).</summary>
	[JsonPropertyName("creation_date")]
	public DateTimeOffset? CreationDate { get; init; }

	/// <summary>When the group was last changed (<c>last_modification_date</c>, epoch seconds).</summary>
	[JsonPropertyName("last_modification_date")]
	public DateTimeOffset? LastModificationDate { get; init; }

	/// <summary>When the group was last changed (<c>timestamp</c>, epoch seconds).</summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset? Timestamp { get; init; }

	/// <summary>Whether the group is shared (<c>shared</c>, sent as 1 or 0).</summary>
	[JsonPropertyName("shared")]
	public bool? Shared { get; init; }

	/// <summary>The owner's username (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public string? Owner { get; init; }

	/// <summary>The owner's ID (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public int? OwnerId { get; init; }

	/// <summary>The owner's name (<c>owner_name</c>).</summary>
	[JsonPropertyName("owner_name")]
	public string? OwnerName { get; init; }

	/// <summary>The owner's UUID (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The caller's permissions on the group (<c>user_permissions</c>), such as 128 (owner).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }

	/// <summary>The permissions everyone else has on the group (<c>default_permissions</c>); only when renaming.</summary>
	[JsonPropertyName("default_permissions")]
	public int? DefaultPermissions { get; init; }

	/// <summary>How many agents the group holds (<c>agents_count</c>).</summary>
	[JsonPropertyName("agents_count")]
	public int? AgentsCount { get; init; }

	/// <summary>The group's agents (<c>agents</c>), filtered and paged as asked; only when getting one group.</summary>
	[JsonPropertyName("agents")]
	public IReadOnlyList<Agent> Agents { get; init; } = [];

	/// <summary>The UUID of the group's container (<c>container_uuid</c>); only when renaming.</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>When the group was created, in Unix milliseconds (<c>created</c>); only when renaming.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When the group was last changed, in Unix milliseconds (<c>modified</c>); only when renaming.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>When the group was created (<c>created_in_seconds</c>, epoch seconds); only when renaming.</summary>
	[JsonPropertyName("created_in_seconds")]
	public DateTimeOffset? CreatedInSeconds { get; init; }

	/// <summary>When the group was last changed (<c>modified_in_seconds</c>, epoch seconds); only when renaming.</summary>
	[JsonPropertyName("modified_in_seconds")]
	public DateTimeOffset? ModifiedInSeconds { get; init; }
}
