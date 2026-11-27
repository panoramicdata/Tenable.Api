using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The scanner that ran a scan.</summary>
public sealed class WasScanner
{
	/// <summary>The name of the scanner group (<c>group_name</c>).</summary>
	[JsonPropertyName("group_name")]
	public string? GroupName { get; init; }
}
