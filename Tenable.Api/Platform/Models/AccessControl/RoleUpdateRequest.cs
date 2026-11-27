using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The new values of a custom role (<c>PUT access-control/v1/roles/{role_uuid}</c>); <see langword="null"/> properties are not sent.</summary>
public sealed class RoleUpdateRequest : RoleRequestBase
{
	/// <summary>The role name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>
	/// The privileges to grant, replacing the current ones (<c>role_permission_strings</c>). Include each application's
	/// toggle privilege, such as <c>WAS.TOGGLE_WAS.USE</c>, with its other privileges, or Tenable answers 400.
	/// </summary>
	[JsonPropertyName("role_permission_strings")]
	public IReadOnlyList<string>? RolePermissionStrings { get; init; }
}
