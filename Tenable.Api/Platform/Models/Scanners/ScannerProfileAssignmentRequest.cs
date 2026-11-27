using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>
/// Scanners to assign to, or remove from, a scanner profile (<c>POST</c> or <c>DELETE scanners/scanners/bulkAssignToProfile</c>).
/// </summary>
public sealed class ScannerProfileAssignmentRequest
{
	/// <summary>The scanner profile's UUID (<c>profile_uuid</c>).</summary>
	[JsonPropertyName("profile_uuid")]
	public Guid? ProfileUuid { get; init; }

	/// <summary>The scanners' UUIDs (<c>scanner_uuids</c>).</summary>
	[JsonPropertyName("scanner_uuids")]
	public IReadOnlyList<Guid>? ScannerUuids { get; init; }
}
