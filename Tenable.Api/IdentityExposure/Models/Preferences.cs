using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The preferences of the current user (<c>GET</c> and <c>PATCH api/preferences</c>); when changing them, <see langword="null"/> properties are left unchanged.</summary>
public sealed class Preferences
{
	/// <summary>The interface language of the current user, for example <c>en_US</c> (<c>language</c>).</summary>
	[JsonPropertyName("language")]
	public string? Language { get; init; }

	/// <summary>The ID of the security profile that the current user sees by default (<c>preferredProfileId</c>).</summary>
	[JsonPropertyName("preferredProfileId")]
	public int? PreferredProfileId { get; init; }
}
