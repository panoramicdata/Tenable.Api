using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The status of a findings export and its chunks.</summary>
public sealed class WasExportStatus : WasExportJob
{
	/// <summary>The chunks ready to download (<c>chunks_available</c>).</summary>
	[JsonPropertyName("chunks_available")]
	public IReadOnlyList<int> ChunksAvailable { get; init; } = [];

	/// <summary>The chunks that failed; request the export again (<c>chunks_failed</c>).</summary>
	[JsonPropertyName("chunks_failed")]
	public IReadOnlyList<int> ChunksFailed { get; init; } = [];

	/// <summary>The chunks that were cancelled (<c>chunks_cancelled</c>).</summary>
	[JsonPropertyName("chunks_cancelled")]
	public IReadOnlyList<int> ChunksCancelled { get; init; } = [];

	/// <summary>The properties the request named (<c>properties</c>).</summary>
	[JsonPropertyName("properties")]
	public IReadOnlyList<string> Properties { get; init; } = [];
}
