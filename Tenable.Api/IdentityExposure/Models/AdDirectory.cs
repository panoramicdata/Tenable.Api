using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A directory: an Active Directory domain that Identity Exposure monitors.</summary>
public sealed class AdDirectory
{
	/// <summary>The ID of the directory (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the directory (domain) (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The IP address or hostname of the domain's primary domain controller (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; init; }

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
	public string? Dns { get; init; }

	/// <summary>The ID of the infrastructure (forest) that the directory belongs to (<c>infrastructureId</c>).</summary>
	[JsonPropertyName("infrastructureId")]
	public int? InfrastructureId { get; init; }

	/// <summary>The name of the infrastructure (forest) that the directory belongs to (<c>infrastructureName</c>).</summary>
	[JsonPropertyName("infrastructureName")]
	public string? InfrastructureName { get; init; }

	/// <summary>The ID of the event at which the last LDAP crawl of the domain ended (<c>ldapInitialized</c>).</summary>
	[JsonPropertyName("ldapInitialized")]
	public long? LdapInitialized { get; init; }

	/// <summary>The ID of the event at which the last SYSVOL crawl of the domain ended (<c>sysvolInitialized</c>).</summary>
	[JsonPropertyName("sysvolInitialized")]
	public long? SysvolInitialized { get; init; }

	/// <summary>The status of the LDAP crawl of the domain (<c>ldapCrawlingStatus</c>).</summary>
	[JsonPropertyName("ldapCrawlingStatus")]
	public string? LdapCrawlingStatus { get; init; }

	/// <summary>The status of the SYSVOL crawl of the domain (<c>sysvolCrawlingStatus</c>).</summary>
	[JsonPropertyName("sysvolCrawlingStatus")]
	public string? SysvolCrawlingStatus { get; init; }

	/// <summary>The ID of the AD object configured as the domain's honey account, or <see langword="null"/> if none is configured (<c>honeyAccountAdObjectId</c>).</summary>
	[JsonPropertyName("honeyAccountAdObjectId")]
	public int? HoneyAccountAdObjectId { get; init; }

	/// <summary>The distinguished name of the AD object configured as the domain's honey account, or <see langword="null"/> if none is configured (<c>honeyAccountDistinguishedName</c>).</summary>
	[JsonPropertyName("honeyAccountDistinguishedName")]
	public string? HoneyAccountDistinguishedName { get; init; }

	/// <summary>The configuration status of the domain's honey account (<c>honeyAccountConfigurationStatus</c>).</summary>
	[JsonPropertyName("honeyAccountConfigurationStatus")]
	public string? HoneyAccountConfigurationStatus { get; init; }

	/// <summary>Whether privileged data is collected from the domain for advanced security analysis (<c>sensitiveDataCollectionIsEnabled</c>).</summary>
	[JsonPropertyName("sensitiveDataCollectionIsEnabled")]
	public bool? SensitiveDataCollectionIsEnabled { get; init; }

	/// <summary>The connectivity status of the privileged data collection (<c>sensitiveDataCollectionStatus</c>).</summary>
	[JsonPropertyName("sensitiveDataCollectionStatus")]
	public string? SensitiveDataCollectionStatus { get; init; }

	/// <summary>Whether the Group Policy Object (GPO) that Indicators of Attack require is installed on the domain (<c>ioaProcedureInstalled</c>).</summary>
	[JsonPropertyName("ioaProcedureInstalled")]
	public bool? IoaProcedureInstalled { get; init; }

	/// <summary>The reason that the Indicators of Attack GPO installation failed (<c>ioaProcedureFailureReason</c>).</summary>
	[JsonPropertyName("ioaProcedureFailureReason")]
	public string? IoaProcedureFailureReason { get; init; }

	/// <summary>A description of why the Indicators of Attack GPO installation failed, and the action to take (<c>ioaProcedureFailureDescription</c>).</summary>
	[JsonPropertyName("ioaProcedureFailureDescription")]
	public string? IoaProcedureFailureDescription { get; init; }

	/// <summary>The ID of the relay that connects to the domain controller (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }

	/// <summary>The unique identifier (UUID) of the relay that connects to the domain controller (<c>relayUuid</c>).</summary>
	[JsonPropertyName("relayUuid")]
	public string? RelayUuid { get; init; }

	/// <summary>The unique identifier (UUID) of the directory (<c>directoryUuid</c>).</summary>
	[JsonPropertyName("directoryUuid")]
	public Guid? DirectoryUuid { get; init; }
}
