using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A tag, or all assets or tags, to which a permission applies.</summary>
public sealed class PermissionObject
{
	/// <summary>The kind of object (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public PermissionObjectType? Type { get; init; }

	/// <summary>The tag UUID (<c>uuid</c>); only for <see cref="PermissionObjectType.Tag"/>.</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The tag (<c>name</c>), as <c>Category,Value</c> in a request; only for <see cref="PermissionObjectType.Tag"/>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
