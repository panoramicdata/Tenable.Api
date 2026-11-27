using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The API key of the current user.</summary>
public sealed class ApiKey
{
	/// <summary>The API key of the current user (<c>key</c>).</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }
}
