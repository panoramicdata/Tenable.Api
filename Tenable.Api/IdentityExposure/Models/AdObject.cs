using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An Active Directory object (LDAP entry or SYSVOL file) and its attributes.</summary>
public class AdObject
{
	/// <summary>The ID of the AD object (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The ID of the directory that the AD object belongs to (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The unique identifier of the AD object, in the form <c>&lt;directoryId>:&lt;object GUID></c> (<c>objectId</c>).</summary>
	[JsonPropertyName("objectId")]
	public string? ObjectId { get; init; }

	/// <summary>The source of the AD object: <c>LDAP</c> for directory objects, or <c>SYSVOL</c> for Group Policy Object (GPO) files (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The attributes of the AD object (<c>objectAttributes</c>).</summary>
	[JsonPropertyName("objectAttributes")]
	public IReadOnlyList<AttributeValue> ObjectAttributes { get; init; } = [];
}
