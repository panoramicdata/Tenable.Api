using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A partner or distributor in a quote.</summary>
public sealed class QuoteParty
{
	/// <summary>The ID in the Tenable MSSP Portal (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public required string Id { get; init; }

	/// <summary>The name in the Tenable MSSP Portal (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The licensing management system customer ID (<c>lms_customer_id</c>).</summary>
	[JsonPropertyName("lms_customer_id")]
	public required string LmsCustomerId { get; init; }
}
