using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The changes to a customer account's domain (<c>PUT mssp/domains/account/{account_uuid}</c>).</summary>
public sealed class DomainUpdateRequest
{
	/// <summary>The domain to update (<c>domain_name</c>).</summary>
	[JsonPropertyName("domain_name")]
	public string? DomainName { get; init; }

	/// <summary>The new status; a domain Tenable Attack Surface Management uses cannot be disabled (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public DomainStatus? Status { get; init; }

	/// <summary>The new type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public DomainType? Type { get; init; }
}
