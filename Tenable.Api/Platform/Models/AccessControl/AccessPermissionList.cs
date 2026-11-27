using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The permissions of the container (<c>GET api/v3/access-control/permissions</c>).</summary>
public sealed class AccessPermissionList
{
	/// <summary>The permissions (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<AccessPermissionDetails> Permissions { get; init; } = [];
}
