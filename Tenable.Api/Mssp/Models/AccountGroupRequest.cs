using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The account group to create, or the new name and members of one (<c>POST mssp/accountGroup</c>, <c>PUT mssp/accountGroup/{account_group_uuid}</c>).</summary>
public sealed class AccountGroupRequest
{
	/// <summary>The name of the group: letters, numbers, spaces, hyphens and underscores (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The UUIDs of the accounts in the group (<c>accountUuids</c>).</summary>
	[JsonPropertyName("accountUuids")]
	public IReadOnlyList<string>? AccountUuids { get; init; }
}
