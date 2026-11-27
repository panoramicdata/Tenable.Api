using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of the inventory exports.</summary>
public sealed class InventoryExportOptions
{
	/// <summary>The properties to export, comma-separated (<c>properties</c>).</summary>
	[AliasAs("properties")]
	public string? Properties { get; init; }

	/// <summary>Whether to name properties by their readable names (<c>use_readable_name</c>).</summary>
	[AliasAs("use_readable_name")]
	public bool? UseReadableName { get; init; }

	/// <summary>The largest chunk, in bytes; Tenable's default is 20 MiB (<c>max_chunk_file_size</c>).</summary>
	[AliasAs("max_chunk_file_size")]
	public long? MaxChunkFileSize { get; init; }

	/// <summary>The property and direction to sort by, as <c>property:direction</c> (<c>sort</c>).</summary>
	[AliasAs("sort")]
	public string? Sort { get; init; }

	/// <summary>The file format; Tenable's default is JSON (<c>file_format</c>).</summary>
	[AliasAs("file_format")]
	public ExportFileFormat? FileFormat { get; init; }

	/// <summary>Whether to compress each chunk with GZIP (<c>compress</c>).</summary>
	[AliasAs("compress")]
	public bool? Compress { get; init; }
}
