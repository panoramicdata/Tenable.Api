using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The filters a Web App Scanning search supports.</summary>
public sealed class WasFilterList
{
	/// <summary>The filters (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<WasFilterDefinition> Filters { get; init; } = [];
}
