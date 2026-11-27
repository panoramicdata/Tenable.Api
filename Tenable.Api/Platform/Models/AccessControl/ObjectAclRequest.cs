using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The access control list to apply to an object (<c>PUT permissions/{object_type}/{object_id}</c>).</summary>
public sealed class ObjectAclRequest
{
	/// <summary>The entries, which replace the object's current list (<c>acls</c>).</summary>
	[JsonPropertyName("acls")]
	public required IReadOnlyList<ObjectAclGrant> Acls { get; init; }
}
