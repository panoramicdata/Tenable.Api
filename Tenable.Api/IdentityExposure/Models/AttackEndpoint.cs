using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The source or destination of an attack.</summary>
public sealed class AttackEndpoint
{
	/// <summary>The IP address of the endpoint, or <see langword="null"/> if it is not available (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; init; }

	/// <summary>The type of the endpoint, or <see langword="null"/> if it is not available (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The hostname of the endpoint, or <see langword="null"/> if it is not available (<c>hostname</c>).</summary>
	[JsonPropertyName("hostname")]
	public string? Hostname { get; init; }
}
