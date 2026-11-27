using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The licensing data of the customer accounts.</summary>
public sealed class CustomerLicensingData
{
	/// <summary>The customer accounts, with their licence usage (<c>accounts</c>).</summary>
	[JsonPropertyName("accounts")]
	public IReadOnlyList<MsspAccount> Accounts { get; init; } = [];
}
