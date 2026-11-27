using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The session token of an authenticated scan.</summary>
public sealed class WasSessionSettings
{
	/// <summary><c>cookie</c> or <c>header</c> (<c>token_type</c>).</summary>
	[JsonPropertyName("token_type")]
	public string? TokenType { get; init; }

	/// <summary>The name of the cookie or header (<c>token_name</c>).</summary>
	[JsonPropertyName("token_name")]
	public string? TokenName { get; init; }
}
