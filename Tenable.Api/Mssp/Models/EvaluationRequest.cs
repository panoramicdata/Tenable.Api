using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The evaluation account to create (<c>POST mssp/accounts/v2/eval</c>).</summary>
public sealed class EvaluationRequest
{
	/// <summary>The name of the customer account (<c>customer_name</c>).</summary>
	[JsonPropertyName("customer_name")]
	public required string CustomerName { get; init; }

	/// <summary>The applications to license: a base tier and its add-ons, or legacy application names (<c>licensed_apps</c>).</summary>
	[JsonPropertyName("licensed_apps")]
	public required IReadOnlyList<string> LicensedApps { get; init; }

	/// <summary>The default contact email address of the account's owner (<c>default_contact_email</c>).</summary>
	[JsonPropertyName("default_contact_email")]
	public required string DefaultContactEmail { get; init; }

	/// <summary>The MSSP partner's email address (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public required string Email { get; init; }

	/// <summary>A unique username for the account, in email format (<c>admin_username</c>).</summary>
	[JsonPropertyName("admin_username")]
	public required string AdminUsername { get; init; }

	/// <summary>The Tenable cloud region that hosts the account, such as <c>US</c> (<c>country</c>).</summary>
	[JsonPropertyName("country")]
	public required string Country { get; init; }
}
