using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>One filter a Web App Scanning search supports.</summary>
public sealed class WasFilterDefinition
{
	/// <summary>The field name to use in a filter (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The display label (<c>readable_name</c>).</summary>
	[JsonPropertyName("readable_name")]
	public string? ReadableName { get; init; }

	/// <summary>The comparison operators the filter supports (<c>operators</c>).</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<string> Operators { get; init; } = [];

	/// <summary>How a user interface presents the filter (<c>control</c>).</summary>
	[JsonPropertyName("control")]
	public WasFilterControl? Control { get; init; }
}
