using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>An MSSP child account: one customer's Tenable instance.</summary>
/// <remarks>
/// <see cref="LicenseExpirationDate"/> is documented as Unix seconds, but Tenable's example (<c>1775817600000</c>) is in
/// milliseconds, so it is kept as the number Tenable sends.
/// </remarks>
public sealed class MsspAccount
{
	/// <summary>The UUID of the account (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The name of the account (<c>container_name</c>).</summary>
	[JsonPropertyName("container_name")]
	public string? ContainerName { get; init; }

	/// <summary>A custom name that helps identify the account (<c>custom_name</c>).</summary>
	[JsonPropertyName("custom_name")]
	public string? CustomName { get; init; }

	/// <summary>The customer's licensing management system ID (<c>lms_customer_id</c>).</summary>
	[JsonPropertyName("lms_customer_id")]
	public string? LmsCustomerId { get; init; }

	/// <summary>The single sign-on username (<c>sso_username</c>).</summary>
	[JsonPropertyName("sso_username")]
	public string? SsoUsername { get; init; }

	/// <summary>The Tenable cloud region of the account, such as <c>us-west-2</c> (<c>region</c>).</summary>
	[JsonPropertyName("region")]
	public string? Region { get; init; }

	/// <summary>The Tenable site that hosts the account (<c>site_id</c>).</summary>
	[JsonPropertyName("site_id")]
	public string? SiteId { get; init; }

	/// <summary>The two-letter country code of the account (<c>country</c>).</summary>
	[JsonPropertyName("country")]
	public string? Country { get; init; }

	/// <summary>The number of assets counted against the licence (<c>licensed_assets</c>).</summary>
	[JsonPropertyName("licensed_assets")]
	public long? LicensedAssets { get; init; }

	/// <summary>The number of assets the account is licensed to scan (<c>licensed_assets_limit</c>).</summary>
	[JsonPropertyName("licensed_assets_limit")]
	public long? LicensedAssetsLimit { get; init; }

	/// <summary>The share of the licensed asset limit in use (<c>license_utilization</c>).</summary>
	[JsonPropertyName("license_utilization")]
	public double? LicenseUtilization { get; init; }

	/// <summary>The Tenable applications the account is licensed for, such as <c>vm</c> (<c>licensed_apps</c>).</summary>
	[JsonPropertyName("licensed_apps")]
	public IReadOnlyList<string> LicensedApps { get; init; } = [];

	/// <summary>When the licence expires, as a Unix timestamp (see remarks) (<c>license_expiration_date</c>).</summary>
	[JsonPropertyName("license_expiration_date")]
	public long? LicenseExpirationDate { get; init; }

	/// <summary>The type of licence, such as <c>vm</c> or <c>ao</c> (<c>licenseType</c>).</summary>
	[JsonPropertyName("licenseType")]
	public string? LicenseType { get; init; }

	/// <summary>Whether the account is an evaluation account (<c>is_eval</c>).</summary>
	[JsonPropertyName("is_eval")]
	public bool? IsEval { get; init; }

	/// <summary>User-defined notes (<c>notes</c>).</summary>
	[JsonPropertyName("notes")]
	public string? Notes { get; init; }

	/// <summary>The UUID of the logo assigned to the account (<c>logo_uuid</c>).</summary>
	[JsonPropertyName("logo_uuid")]
	public string? LogoUuid { get; init; }

	/// <summary>The customer's domains (<c>domains</c>).</summary>
	[JsonPropertyName("domains")]
	public IReadOnlyList<string> Domains { get; init; } = [];

	/// <summary>When the account was created (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the account was last modified (<c>modified</c>).</summary>
	[JsonPropertyName("modified")]
	public DateTimeOffset? Modified { get; init; }
}
