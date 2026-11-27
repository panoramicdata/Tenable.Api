using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The quote to create for a customer (<c>POST mssp/accounts/quote</c>).</summary>
public sealed class QuoteRequest
{
	/// <summary>A unique username for the account, in email format (<c>admin_username</c>).</summary>
	[JsonPropertyName("admin_username")]
	public required string AdminUsername { get; init; }

	/// <summary>The name of the customer account (<c>customer_name</c>).</summary>
	[JsonPropertyName("customer_name")]
	public required string CustomerName { get; init; }

	/// <summary>The customer's partner (<c>partner</c>).</summary>
	[JsonPropertyName("partner")]
	public required QuoteParty Partner { get; init; }

	/// <summary>The customer's distributor (<c>distributor</c>).</summary>
	[JsonPropertyName("distributor")]
	public required QuoteParty Distributor { get; init; }

	/// <summary>The applications to license, with their asset counts (<c>licensed_apps</c>).</summary>
	[JsonPropertyName("licensed_apps")]
	public required IReadOnlyList<QuoteLicensedApp> LicensedApps { get; init; }

	/// <summary>The customer's contact details (<c>contact</c>).</summary>
	[JsonPropertyName("contact")]
	public required QuoteContact Contact { get; init; }

	/// <summary>The Tenable cloud region that hosts the account (<c>region</c>).</summary>
	[JsonPropertyName("region")]
	public required string Region { get; init; }

	/// <summary>Who requested the quote (<c>requester</c>).</summary>
	[JsonPropertyName("requester")]
	public required QuotePerson Requester { get; init; }

	/// <summary>The licensee (<c>licensee</c>).</summary>
	[JsonPropertyName("licensee")]
	public required QuotePerson Licensee { get; init; }
}
