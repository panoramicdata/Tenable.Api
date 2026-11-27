using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The two-factor authentication methods available to the container.</summary>
public sealed class ServerTwoFactorMethods
{
	/// <summary>Whether email-based two-factor authentication is available (<c>smtp</c>).</summary>
	[JsonPropertyName("smtp")]
	public bool? Smtp { get; init; }

	/// <summary>Whether SMS two-factor authentication through Twilio is available (<c>twilio</c>).</summary>
	[JsonPropertyName("twilio")]
	public bool? Twilio { get; init; }
}
