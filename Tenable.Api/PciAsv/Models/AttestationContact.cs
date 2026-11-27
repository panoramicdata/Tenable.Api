using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>The contact details of a PCI attestation's owner.</summary>
public sealed class AttestationContact
{
	/// <summary>The contact's name (<c>contact_name</c>).</summary>
	[JsonPropertyName("contact_name")]
	public string? ContactName { get; init; }

	/// <summary>The contact's email address (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>The contact's title (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; }

	/// <summary>The contact's phone number (<c>phone_number</c>).</summary>
	[JsonPropertyName("phone_number")]
	public string? PhoneNumber { get; init; }

	/// <summary>The contact's company name (<c>company_name</c>).</summary>
	[JsonPropertyName("company_name")]
	public string? CompanyName { get; init; }

	/// <summary>The contact's company URL (<c>company_url</c>).</summary>
	[JsonPropertyName("company_url")]
	public string? CompanyUrl { get; init; }

	/// <summary>The first line of the contact's address (<c>address_1</c>).</summary>
	[JsonPropertyName("address_1")]
	public string? Address1 { get; init; }

	/// <summary>The second line of the contact's address (<c>address_2</c>).</summary>
	[JsonPropertyName("address_2")]
	public string? Address2 { get; init; }

	/// <summary>The contact's city (<c>city</c>).</summary>
	[JsonPropertyName("city")]
	public string? City { get; init; }

	/// <summary>The contact's state (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>The contact's postal code (<c>zip_code</c>).</summary>
	[JsonPropertyName("zip_code")]
	public string? ZipCode { get; init; }

	/// <summary>The contact's country (<c>country</c>).</summary>
	[JsonPropertyName("country")]
	public string? Country { get; init; }

	/// <summary>When the attestation was submitted (<c>submitted_at</c>).</summary>
	[JsonPropertyName("submitted_at")]
	public DateTimeOffset? SubmittedAt { get; init; }

	/// <summary>The username of the submitter (<c>submitted_by_username</c>).</summary>
	[JsonPropertyName("submitted_by_username")]
	public string? SubmittedByUsername { get; init; }

	/// <summary>The UUID of the submitter (<c>submitted_by_id</c>).</summary>
	[JsonPropertyName("submitted_by_id")]
	public Guid? SubmittedById { get; init; }

	/// <summary>Why the dispute failed (<c>dispute_failure_reason</c>).</summary>
	[JsonPropertyName("dispute_failure_reason")]
	public string? DisputeFailureReason { get; init; }

	/// <summary>Comments on the dispute failure (<c>dispute_failure_comments</c>).</summary>
	[JsonPropertyName("dispute_failure_comments")]
	public string? DisputeFailureComments { get; init; }
}
