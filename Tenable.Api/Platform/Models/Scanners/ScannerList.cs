using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A list of scanners.</summary>
public sealed class ScannerList
{
	/// <summary>The scanners (<c>scanners</c>).</summary>
	[JsonPropertyName("scanners")]
	public IReadOnlyList<Scanner> Scanners { get; init; } = [];
}
