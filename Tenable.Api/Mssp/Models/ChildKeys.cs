using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>Read-only API keys generated for a child container.</summary>
public sealed class ChildKeys
{
	/// <summary>The UUID of the parent container (<c>parent_container_uuid</c>).</summary>
	[JsonPropertyName("parent_container_uuid")]
	public Guid? ParentContainerUuid { get; init; }

	/// <summary>The UUID of the child container (<c>child_container_uuid</c>).</summary>
	[JsonPropertyName("child_container_uuid")]
	public Guid? ChildContainerUuid { get; init; }

	/// <summary>The cloud region of the child container (<c>child_container_site</c>).</summary>
	[JsonPropertyName("child_container_site")]
	public string? ChildContainerSite { get; init; }

	/// <summary>The UUID of the read-only user the keys belong to (<c>keys_user_uuid</c>).</summary>
	[JsonPropertyName("keys_user_uuid")]
	public Guid? KeysUserUuid { get; init; }

	/// <summary>The access key; pair it with the secret key (<c>access_key</c>).</summary>
	[JsonPropertyName("access_key")]
	public string? AccessKey { get; init; }

	/// <summary>The secret key; pair it with the access key (<c>secret_key</c>).</summary>
	[JsonPropertyName("secret_key")]
	public string? SecretKey { get; init; }

	/// <summary>When the keys expire (<c>keys_expiration_epoch_seconds</c>).</summary>
	[JsonPropertyName("keys_expiration_epoch_seconds")]
	public DateTimeOffset? ExpiresAt { get; init; }

	/// <summary>Whether the parent and child containers are in different cloud regions (<c>remote</c>).</summary>
	[JsonPropertyName("remote")]
	public bool? Remote { get; init; }

	/// <summary>When the keys expire, as text (<c>_validity_info</c>).</summary>
	[JsonPropertyName("_validity_info")]
	public string? ValidityInfo { get; init; }
}
