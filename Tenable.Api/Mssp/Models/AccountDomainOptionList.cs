using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domains of a child account (<c>GET mssp/accounts/{account_uuid}/domains</c>).</summary>
public sealed class AccountDomainOptionList
{
	/// <summary>The domains (<c>domains</c>).</summary>
	[JsonPropertyName("domains")]
	public IReadOnlyList<AccountDomainOption> Domains { get; init; } = [];
}
