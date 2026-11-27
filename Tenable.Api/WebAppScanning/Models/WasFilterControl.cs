using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>How a user interface presents a Web App Scanning filter.</summary>
public sealed class WasFilterControl
{
	/// <summary>The kind of control (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>A regular expression that validates input (<c>regex</c>).</summary>
	[JsonPropertyName("regex")]
	public string? Regex { get; init; }

	/// <summary>A human-readable hint of the expected input (<c>readable_regex</c>).</summary>
	[JsonPropertyName("readable_regex")]
	public string? ReadableRegex { get; init; }

	/// <summary>The maximum length of the filter text (<c>max_length</c>).</summary>
	[JsonPropertyName("max_length")]
	public int? MaxLength { get; init; }

	/// <summary>The valid values (<c>list</c>).</summary>
	[JsonPropertyName("list")]
	public IReadOnlyList<string> Values { get; init; } = [];
}
