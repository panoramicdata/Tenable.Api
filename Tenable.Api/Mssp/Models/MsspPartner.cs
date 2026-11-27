using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>An MSSP partner.</summary>
public sealed class MsspPartner
{
	/// <summary>The ID in the Tenable MSSP Portal (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The name in the Tenable MSSP Portal (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The licensing management system customer ID (<c>lms_customer_id</c>).</summary>
	[JsonPropertyName("lms_customer_id")]
	public string? LmsCustomerId { get; init; }

	/// <summary>The partner's contact email address (<c>contact_email</c>).</summary>
	[JsonPropertyName("contact_email")]
	public string? ContactEmail { get; init; }
}
