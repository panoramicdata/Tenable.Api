using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The user group to create (<c>POST groups</c>) or the new values of one (<c>PUT groups/{group_uuid}</c>).</summary>
public sealed class UserGroupRequest
{
	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>
	/// Whether SAML single sign-on adds and removes the group's users (<c>managed_by_saml</c>); <see langword="null"/>
	/// keeps the current setting on update.
	/// </summary>
	[JsonPropertyName("managed_by_saml")]
	public bool? ManagedBySaml { get; init; }
}
