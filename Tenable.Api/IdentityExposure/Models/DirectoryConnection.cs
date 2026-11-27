using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The connection details of a directory's primary domain controller, as given, read and changed.</summary>
public abstract class DirectoryConnection
{
	/// <summary>The type of directory (<c>type</c>), such as <c>ADDS</c>.</summary>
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

	/// <summary>Whether privileged data is collected from the domain for advanced security analysis (<c>sensitiveDataCollectionIsEnabled</c>).</summary>
	[JsonPropertyName("sensitiveDataCollectionIsEnabled")]
	public bool? SensitiveDataCollectionIsEnabled { get; init; }
}
