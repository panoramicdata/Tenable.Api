using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The result of creating an account group.</summary>
public sealed class AccountGroupCreated
{
	/// <summary>The UUID of the new account group (<c>account_group_uuid</c>).</summary>
	[JsonPropertyName("account_group_uuid")]
	public Guid? AccountGroupUuid { get; init; }
}
