using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>Scan counts by status.</summary>
public sealed class ScanStatusCount
{
	/// <summary>Running scans (<c>running_scans_count</c>).</summary>
	[JsonPropertyName("running_scans_count")]
	public int? Running { get; init; }

	/// <summary>Aborted scans (<c>aborted_scans_count</c>).</summary>
	[JsonPropertyName("aborted_scans_count")]
	public int? Aborted { get; init; }

	/// <summary>Completed scans (<c>completed_scans_count</c>).</summary>
	[JsonPropertyName("completed_scans_count")]
	public int? Completed { get; init; }

	/// <summary>Canceled scans (<c>canceled_scans_count</c>).</summary>
	[JsonPropertyName("canceled_scans_count")]
	public int? Canceled { get; init; }
}
