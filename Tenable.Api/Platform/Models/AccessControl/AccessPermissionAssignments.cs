using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The permissions granted to a user or group, and those not granted to it.</summary>
public sealed class AccessPermissionAssignments
{
	/// <summary>The permissions granted (<c>permissions_granted</c>).</summary>
	[JsonPropertyName("permissions_granted")]
	public IReadOnlyList<AccessPermissionDetails> PermissionsGranted { get; init; } = [];

	/// <summary>The permissions that exist but are not granted (<c>permissions_available</c>); always empty for the current user.</summary>
	[JsonPropertyName("permissions_available")]
	public IReadOnlyList<AccessPermissionDetails> PermissionsAvailable { get; init; } = [];
}
