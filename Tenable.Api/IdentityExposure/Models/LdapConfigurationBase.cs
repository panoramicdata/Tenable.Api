using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The LDAP authentication settings that can be both read and changed.</summary>
public abstract class LdapConfigurationBase
{
	/// <summary>Whether LDAP authentication is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The URL of the LDAP server, beginning with <c>ldap://</c> or <c>ldaps://</c> and ending with the domain name and port (<c>url</c>).</summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; }

	/// <summary>The service account that searches the LDAP server for users, as a distinguished name (DN), SAM account name or user principal name (<c>searchUserDN</c>).</summary>
	[JsonPropertyName("searchUserDN")]
	public string? SearchUserDn { get; init; }

	/// <summary>The password of the service account (<c>searchUserPassword</c>).</summary>
	[JsonPropertyName("searchUserPassword")]
	public string? SearchUserPassword { get; init; }

	/// <summary>The LDAP directory to search for users, beginning with <c>DC=</c> or <c>OU=</c> (<c>userSearchBase</c>).</summary>
	[JsonPropertyName("userSearchBase")]
	public string? UserSearchBase { get; init; }

	/// <summary>The LDAP filter that matches users who sign in (<c>userSearchFilter</c>).</summary>
	[JsonPropertyName("userSearchFilter")]
	public string? UserSearchFilter { get; init; }

	/// <summary>Whether to use SASL binding with the LDAP server (<c>enableSaslBinding</c>).</summary>
	[JsonPropertyName("enableSaslBinding")]
	public bool? EnableSaslBinding { get; init; }

	/// <summary>The ID of the relay that connects to the LDAP server (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }
}
