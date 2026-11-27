using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user group.</summary>
public sealed class UserGroup
{
	/// <summary>The group UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The group ID (<c>id</c>); 0 for the default All Users group.</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The UUID of the container the group belongs to (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>How many users the group holds (<c>user_count</c>); only on list and update responses.</summary>
	[JsonPropertyName("user_count")]
	public int? UserCount { get; init; }

	/// <summary>
	/// Whether SAML single sign-on adds and removes the group's users (<c>managed_by_saml</c>); absent when never set.
	/// </summary>
	[JsonPropertyName("managed_by_saml")]
	public bool? ManagedBySaml { get; init; }

	/// <summary>Whether the group cannot be changed (<c>immutable</c>); only on the All Users group.</summary>
	[JsonPropertyName("immutable")]
	public bool? Immutable { get; init; }

	/// <summary>Whether users cannot be added to or removed from the group (<c>membership_fixed</c>); only on the All Users group.</summary>
	[JsonPropertyName("membership_fixed")]
	public bool? MembershipFixed { get; init; }
}
