using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The scans running on a scanner (<c>GET scanners/{scanner_id}/scans</c>).</summary>
public sealed class RunningScanList
{
	/// <summary>The scans (<c>scans</c>).</summary>
	[JsonPropertyName("scans")]
	public IReadOnlyList<RunningScan> Scans { get; init; } = [];
}
