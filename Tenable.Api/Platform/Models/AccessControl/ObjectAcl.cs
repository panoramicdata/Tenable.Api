using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The access control list of an object (<c>GET permissions/{object_type}/{object_id}</c>).</summary>
public sealed class ObjectAcl
{
	/// <summary>The entries (<c>acls</c>).</summary>
	[JsonPropertyName("acls")]
	public IReadOnlyList<ObjectAclEntry> Acls { get; init; } = [];
}
