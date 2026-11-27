using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The child accounts of an MSSP.</summary>
public sealed class MsspAccountList
{
	/// <summary>The child accounts (<c>accounts</c>).</summary>
	[JsonPropertyName("accounts")]
	public IReadOnlyList<MsspAccount> Accounts { get; init; } = [];
}
