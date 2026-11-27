using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Permissions on a tag value granted to one user, group or role.</summary>
public sealed class TagPermissionGrant
{
	/// <summary>The user, group or role UUID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>Its name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>What it is (<c>type</c>): <c>USER</c>, <c>GROUP</c> or <c>ROLE</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The permissions (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<string>? Permissions { get; init; }
}
