using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The new values of a user (<c>PUT users/{user_id}</c>); <see langword="null"/> properties are not sent.</summary>
public sealed class UserUpdateRequest
{
	/// <summary>The user role as a number (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The user's name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The email address (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>Whether the account is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }
}
