using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A new scanner group (<c>POST scanner-groups</c>).</summary>
public sealed class ScannerGroupCreateRequest
{
	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The group type (<c>type</c>); Tenable's only type, and default, is <c>load_balancing</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }
}
