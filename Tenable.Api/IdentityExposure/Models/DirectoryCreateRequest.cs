using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A directory (Active Directory domain) to monitor (<c>POST api/directories</c>).</summary>
public sealed class DirectoryCreateRequest
{
	/// <summary>The ID of the infrastructure (forest) that the directory belongs to (<c>infrastructureId</c>).</summary>
	[JsonPropertyName("infrastructureId")]
	public required int InfrastructureId { get; init; }

	/// <summary>The name of the domain (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The IP address or hostname of the domain's primary domain controller (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public required string Ip { get; init; }

	/// <summary>The type of directory (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The LDAP port of the primary domain controller (<c>ldapPort</c>).</summary>
	[JsonPropertyName("ldapPort")]
	public int? LdapPort { get; init; }

	/// <summary>The global catalog port of the primary domain controller (<c>globalCatalogPort</c>).</summary>
	[JsonPropertyName("globalCatalogPort")]
	public int? GlobalCatalogPort { get; init; }

	/// <summary>The SMB port of the primary domain controller (<c>smbPort</c>).</summary>
	[JsonPropertyName("smbPort")]
	public int? SmbPort { get; init; }

	/// <summary>The fully qualified domain name (FQDN) of the domain (<c>dns</c>).</summary>
	[JsonPropertyName("dns")]
	public required string Dns { get; init; }

	/// <summary>Whether to collect privileged data from the domain for advanced security analysis (<c>sensitiveDataCollectionIsEnabled</c>).</summary>
	[JsonPropertyName("sensitiveDataCollectionIsEnabled")]
	public bool? SensitiveDataCollectionIsEnabled { get; init; }

	/// <summary>The ID of the relay that connects to the domain controller. Required in SaaS deployments (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }
}
