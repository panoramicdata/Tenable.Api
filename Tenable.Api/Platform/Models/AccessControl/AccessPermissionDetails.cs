using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A permission: actions granted to users or groups on tags or assets (<c>api/v3/access-control/permissions</c>).</summary>
public sealed class AccessPermissionDetails
{
	/// <summary>The permission UUID (<c>permission_uuid</c>).</summary>
	[JsonPropertyName("permission_uuid")]
	public string? PermissionUuid { get; init; }

	/// <summary>The permission name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The users or groups granted the permission (<c>subjects</c>).</summary>
	[JsonPropertyName("subjects")]
	public IReadOnlyList<PermissionSubject> Subjects { get; init; } = [];

	/// <summary>The actions granted (<c>actions</c>), such as <c>CanView</c>, <c>CanScan</c>, <c>CanEdit</c> or <c>CanUse</c>.</summary>
	[JsonPropertyName("actions")]
	public IReadOnlyList<string> Actions { get; init; } = [];

	/// <summary>The tags or assets the permission applies to (<c>objects</c>).</summary>
	[JsonPropertyName("objects")]
	public IReadOnlyList<PermissionObject> Objects { get; init; } = [];

	/// <summary>When the permission was created, in Unix milliseconds (<c>created_at</c>); absent on system permissions.</summary>
	[JsonPropertyName("created_at")]
	public long? CreatedAt { get; init; }

	/// <summary>Who created the permission (<c>created_by</c>), or <c>System</c>.</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>When the permission was last updated, in Unix milliseconds (<c>updated_at</c>); absent until it is.</summary>
	[JsonPropertyName("updated_at")]
	public long? UpdatedAt { get; init; }

	/// <summary>Who last updated the permission (<c>updated_by</c>).</summary>
	[JsonPropertyName("updated_by")]
	public string? UpdatedBy { get; init; }
}
