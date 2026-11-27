using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The name and UUID of a role assigned to a user.</summary>
public sealed class UserRoleSummary
{
	/// <summary>The role name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The role UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }
}
