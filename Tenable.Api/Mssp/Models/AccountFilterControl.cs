using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>How a user interface presents an MSSP account filter.</summary>
public sealed class AccountFilterControl
{
	/// <summary>The kind of control, such as <c>entry</c> or <c>dropdown_multi</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>A regular expression that validates input (<c>regex</c>).</summary>
	[JsonPropertyName("regex")]
	public string? Regex { get; init; }

	/// <summary>A human-readable hint of the expected input (<c>readable_regex</c>).</summary>
	[JsonPropertyName("readable_regex")]
	public string? ReadableRegex { get; init; }

	/// <summary>The maximum length of the filter text (Tenable sends a number or a string) (<c>maxlength</c>).</summary>
	[JsonPropertyName("maxlength")]
	public string? MaxLength { get; init; }

	/// <summary>The values to choose from, for a pick list (<c>list</c>).</summary>
	[JsonPropertyName("list")]
	public IReadOnlyList<AccountFilterChoice> Choices { get; init; } = [];
}
