using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The custom role to create (<c>POST access-control/v1/roles</c>).</summary>
public sealed class RoleCreateRequest : RoleRequestBase
{
	/// <summary>The role name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>
	/// The privileges to grant (<c>role_permission_strings</c>). Include each application's toggle privilege, such as
	/// <c>WAS.TOGGLE_WAS.USE</c>, with its other privileges, or Tenable answers 400.
	/// </summary>
	[JsonPropertyName("role_permission_strings")]
	public required IReadOnlyList<string> RolePermissionStrings { get; init; }
}
