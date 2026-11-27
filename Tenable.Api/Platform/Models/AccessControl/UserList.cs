using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A list of users (<c>GET users</c>, <c>GET groups/{group_uuid}/users</c>).</summary>
public sealed class UserList
{
	/// <summary>The users (<c>users</c>).</summary>
	[JsonPropertyName("users")]
	public IReadOnlyList<User> Users { get; init; } = [];
}
