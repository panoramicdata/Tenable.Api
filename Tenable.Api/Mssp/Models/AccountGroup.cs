using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>An MSSP account group.</summary>
public sealed class AccountGroup
{
	/// <summary>The UUID of the account group (<c>accountGroupUuid</c>).</summary>
	[JsonPropertyName("accountGroupUuid")]
	public Guid? AccountGroupUuid { get; init; }

	/// <summary>The UUID of the group's parent container (<c>parentContainerUuid</c>).</summary>
	[JsonPropertyName("parentContainerUuid")]
	public Guid? ParentContainerUuid { get; init; }

	/// <summary>The name of the account group (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>When the group was last modified (<c>lastModified</c>).</summary>
	[JsonPropertyName("lastModified")]
	public DateTimeOffset? LastModified { get; init; }

	/// <summary>The number of accounts in the group (<c>count</c>).</summary>
	[JsonPropertyName("count")]
	public int? Count { get; init; }

	/// <summary>The UUIDs of the accounts in the group (<c>accountUuids</c>).</summary>
	[JsonPropertyName("accountUuids")]
	public IReadOnlyList<string> AccountUuids { get; init; } = [];
}
