using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>Renames a scanner group (<c>PUT scanner-groups/{group_id}</c>).</summary>
public sealed class ScannerGroupUpdateRequest
{
	/// <summary>The new name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
