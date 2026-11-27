using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>Whether to enable or disable a user account (<c>PUT users/{user_id}/enabled</c>).</summary>
public sealed class UserEnabledRequest
{
	/// <summary><see langword="true"/> to enable the account, <see langword="false"/> to disable it (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public required bool Enabled { get; init; }
}
