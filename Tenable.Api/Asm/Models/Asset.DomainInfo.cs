using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <content>WHOIS registration data of the domain (<c>domaininfo.*</c>).</content>
public sealed partial class Asset
{
	/// <summary>Administrative contact email of the Asset (<c>domaininfo.administrativecontact_email</c>).</summary>
	[JsonPropertyName("domaininfo.administrativecontact_email")]
	public string? WhoisAdministrativeContactEmail { get; init; }

	/// <summary>Administrative contact name of the Asset (<c>domaininfo.administrativecontact_name</c>).</summary>
	[JsonPropertyName("domaininfo.administrativecontact_name")]
	public string? WhoisAdministrativeContactName { get; init; }

	/// <summary>Administrative contact organization of the Asset (<c>domaininfo.administrativecontact_organization</c>).</summary>
	[JsonPropertyName("domaininfo.administrativecontact_organization")]
	public string? WhoisAdministrativeContactOrganization { get; init; }

	/// <summary>Billing contact email of the Asset (<c>domaininfo.billingcontact_email</c>).</summary>
	[JsonPropertyName("domaininfo.billingcontact_email")]
	public string? WhoisBillingContactEmail { get; init; }

	/// <summary>Contact email of the Asset (<c>domaininfo.contactemail</c>).</summary>
	[JsonPropertyName("domaininfo.contactemail")]
	public string? WhoisContactEmail { get; init; }

	/// <summary>Expire date of the Asset (<c>domaininfo.expiresdate</c>).</summary>
	[JsonPropertyName("domaininfo.expiresdate")]
	public DateTimeOffset? WhoisExpiresDate { get; init; }

	/// <summary>Nameservers (<c>domaininfo.fdns_nameservers</c>).</summary>
	[JsonPropertyName("domaininfo.fdns_nameservers")]
	public IReadOnlyList<string> WhoisNameservers { get; init; } = [];

	/// <summary>Registrant city of the Asset (<c>domaininfo.registrant_city</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_city")]
	public string? WhoisRegistrantCity { get; init; }

	/// <summary>Registrant country / region of the Asset (<c>domaininfo.registrant_country</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_country")]
	public string? WhoisRegistrantCountry { get; init; }

	/// <summary>Registrant email of the Asset (<c>domaininfo.registrant_email</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_email")]
	public string? WhoisRegistrantEmail { get; init; }

	/// <summary>Registrant fax of the Asset (<c>domaininfo.registrant_fax</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_fax")]
	public string? WhoisRegistrantFax { get; init; }

	/// <summary>Registrant name of the Asset (<c>domaininfo.registrant_name</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_name")]
	public string? WhoisRegistrantName { get; init; }

	/// <summary>Registrant postal code of the Asset (<c>domaininfo.registrant_postalcode</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_postalcode")]
	public string? WhoisRegistrantPostalCode { get; init; }

	/// <summary>Registrant state of the Asset (<c>domaininfo.registrant_state</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_state")]
	public string? WhoisRegistrantState { get; init; }

	/// <summary>Registrant street 1 of the Asset (<c>domaininfo.registrant_street1</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_street1")]
	public string? WhoisRegistrantStreet1 { get; init; }

	/// <summary>Registrant street 2 of the Asset (<c>domaininfo.registrant_street2</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_street2")]
	public string? WhoisRegistrantStreet2 { get; init; }

	/// <summary>Registrant street 3 of the Asset (<c>domaininfo.registrant_street3</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_street3")]
	public string? WhoisRegistrantStreet3 { get; init; }

	/// <summary>Registrant street 4 of the Asset (<c>domaininfo.registrant_street4</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_street4")]
	public string? WhoisRegistrantStreet4 { get; init; }

	/// <summary>Registrar name of the Asset (<c>domaininfo.registrarname</c>).</summary>
	[JsonPropertyName("domaininfo.registrarname")]
	public string? WhoisRegistrarName { get; init; }

	/// <summary>Status of the Asset (<c>domaininfo.status</c>).</summary>
	[JsonPropertyName("domaininfo.status")]
	public string? WhoisStatus { get; init; }

	/// <summary>Technical contact email of the Asset (<c>domaininfo.technicalcontact_email</c>).</summary>
	[JsonPropertyName("domaininfo.technicalcontact_email")]
	public string? WhoisTechnicalContactEmail { get; init; }

	/// <summary>Zone contact email of the Asset (<c>domaininfo.zonecontact_email</c>).</summary>
	[JsonPropertyName("domaininfo.zonecontact_email")]
	public string? WhoisZoneContactEmail { get; init; }

	/// <summary>Registrant organization of the Asset (<c>domaininfo.registrant_organization</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_organization")]
	public string? WhoisRegistrantOrganization { get; init; }

	/// <summary>Registrant telephone of the Asset (<c>domaininfo.registrant_telephone</c>).</summary>
	[JsonPropertyName("domaininfo.registrant_telephone")]
	public string? WhoisRegistrantTelephone { get; init; }

	/// <summary>Administrative contact telephone of the Asset (<c>domaininfo.administrativecontact_telephone</c>).</summary>
	[JsonPropertyName("domaininfo.administrativecontact_telephone")]
	public string? WhoisAdministrativeContactTelephone { get; init; }

	/// <summary>Technical contact organization of the Asset (<c>domaininfo.technicalcontact_organization</c>).</summary>
	[JsonPropertyName("domaininfo.technicalcontact_organization")]
	public string? WhoisTechnicalContactOrganization { get; init; }

	/// <summary>Technical contact name of the Asset (<c>domaininfo.technicalcontact_name</c>).</summary>
	[JsonPropertyName("domaininfo.technicalcontact_name")]
	public string? WhoisTechnicalContactName { get; init; }
}
