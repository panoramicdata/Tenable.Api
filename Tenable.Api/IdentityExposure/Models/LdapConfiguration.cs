using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The LDAP authentication settings.</summary>
public sealed class LdapConfiguration : LdapConfigurationBase
{
	/// <summary>The groups whose members can sign in, each with the default security profile and roles for users created at their first sign-in (<c>allowedGroups</c>).</summary>
	[JsonPropertyName("allowedGroups")]
	public IReadOnlyList<AllowedGroup> AllowedGroups { get; init; } = [];

	/// <summary>The unique identifier (UUID) of the relay that connects to the LDAP server, or <see langword="null"/> (<c>relayUuid</c>).</summary>
	[JsonPropertyName("relayUuid")]
	public string? RelayUuid { get; init; }
}
