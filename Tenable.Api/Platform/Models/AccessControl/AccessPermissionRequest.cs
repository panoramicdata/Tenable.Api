using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>
/// A whole permission to create (<c>POST api/v3/access-control/permissions</c>) or to replace one with
/// (<c>PUT api/v3/access-control/permissions/{permission_uuid}</c>).
/// </summary>
public sealed class AccessPermissionRequest
{
	/// <summary>
	/// The permission name (<c>name</c>): unique, at most 255 characters, letters, digits, underscores, dashes,
	/// parentheses, brackets and colons.
	/// </summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>
	/// The actions to grant (<c>actions</c>): <c>CanScan</c>, <c>CanView</c>, <c>CanEdit</c> or <c>CanUse</c> (and the MSSP
	/// and impersonation actions). <see cref="PermissionObjectType.AllAssets"/> takes only <c>CanView</c> and <c>CanScan</c>;
	/// tags only <c>CanUse</c> and <c>CanEdit</c>.
	/// </summary>
	[JsonPropertyName("actions")]
	public required IReadOnlyList<string> Actions { get; init; }

	/// <summary>The tags or assets the permission applies to (<c>objects</c>).</summary>
	[JsonPropertyName("objects")]
	public required IReadOnlyList<PermissionObject> Objects { get; init; }

	/// <summary>The users or groups to grant the permission to (<c>subjects</c>).</summary>
	[JsonPropertyName("subjects")]
	public required IReadOnlyList<PermissionSubject> Subjects { get; init; }
}
