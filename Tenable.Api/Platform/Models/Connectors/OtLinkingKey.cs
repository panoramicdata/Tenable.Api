using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>A linking key and site for creating an OT connector.</summary>
public sealed class OtLinkingKey
{
	/// <summary>The linking key (<c>x-linking-key</c>). Treat it as a secret.</summary>
	[JsonPropertyName("x-linking-key")]
	public string? LinkingKey { get; init; }

	/// <summary>The target site (<c>x-target-site</c>), such as <c>us-2b</c>.</summary>
	[JsonPropertyName("x-target-site")]
	public string? TargetSite { get; init; }
}
