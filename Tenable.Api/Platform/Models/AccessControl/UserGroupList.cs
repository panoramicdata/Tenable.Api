using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The user groups of the container (<c>GET groups</c>).</summary>
public sealed class UserGroupList
{
	/// <summary>The groups (<c>groups</c>).</summary>
	[JsonPropertyName("groups")]
	public IReadOnlyList<UserGroup> Groups { get; init; } = [];
}
