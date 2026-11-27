using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The filters <c>GET mssp/accounts</c> supports.</summary>
public sealed class AccountFilters
{
	/// <summary>The fields a wildcard search looks in (<c>wildcard_fields</c>).</summary>
	[JsonPropertyName("wildcard_fields")]
	public IReadOnlyList<string> WildcardFields { get; init; } = [];

	/// <summary>The filters (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AccountFilter> Filters { get; init; } = [];
}
