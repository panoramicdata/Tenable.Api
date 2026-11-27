using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes the LDAP authentication settings (<c>PATCH api/ldap-configuration</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class LdapConfigurationUpdateRequest : LdapConfigurationBase
{
	/// <summary>The groups whose members can sign in, each with the default security profile and roles for users created at their first sign-in (<c>allowedGroups</c>).</summary>
	[JsonPropertyName("allowedGroups")]
	public IReadOnlyList<AllowedGroup>? AllowedGroups { get; init; }
}
