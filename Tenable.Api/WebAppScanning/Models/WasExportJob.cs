using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Web App Scanning findings export job.</summary>
/// <remarks>
/// <see cref="Created"/> is documented as a Unix timestamp, and Tenable's examples are in milliseconds, so it is kept as
/// the number Tenable sends.
/// </remarks>
public class WasExportJob
{
	/// <summary>The UUID of the export (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The status, such as <c>QUEUED</c>, <c>PROCESSING</c> or <c>FINISHED</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>Why the export failed or finished with errors (<c>reason</c>).</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }

	/// <summary>The number of chunks (<c>total_chunks</c>).</summary>
	[JsonPropertyName("total_chunks")]
	public int? TotalChunks { get; init; }

	/// <summary>The number of chunks ready to download (<c>chunks_available_count</c>).</summary>
	[JsonPropertyName("chunks_available_count")]
	public int? ChunksAvailableCount { get; init; }

	/// <summary>The number of empty chunks (<c>empty_chunks_count</c>).</summary>
	[JsonPropertyName("empty_chunks_count")]
	public int? EmptyChunksCount { get; init; }

	/// <summary>The number of processed chunks (<c>finished_chunks</c>).</summary>
	[JsonPropertyName("finished_chunks")]
	public int? FinishedChunks { get; init; }

	/// <summary>The number of assets per chunk (<c>num_assets_per_chunk</c>).</summary>
	[JsonPropertyName("num_assets_per_chunk")]
	public int? NumAssetsPerChunk { get; init; }

	/// <summary>The filters of the request (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public JsonElement? Filters { get; init; }

	/// <summary>When the job was created, as a Unix timestamp (see remarks) (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }
}
