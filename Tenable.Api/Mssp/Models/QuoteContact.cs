using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The customer's contact details in a quote.</summary>
public sealed class QuoteContact
{
	/// <summary>The default contact email address (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public required string Email { get; init; }

	/// <summary>The street address (<c>street</c>).</summary>
	[JsonPropertyName("street")]
	public required string Street { get; init; }

	/// <summary>The city (<c>city</c>).</summary>
	[JsonPropertyName("city")]
	public required string City { get; init; }

	/// <summary>The state, such as <c>MD</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public required string State { get; init; }

	/// <summary>The postal code (<c>zip</c>).</summary>
	[JsonPropertyName("zip")]
	public required string Zip { get; init; }

	/// <summary>The country, as an ISO 3166-1 alpha-2 code such as <c>US</c> (<c>country</c>).</summary>
	[JsonPropertyName("country")]
	public required string Country { get; init; }

	/// <summary>The customer's website (<c>website</c>).</summary>
	[JsonPropertyName("website")]
	public required string Website { get; init; }
}
