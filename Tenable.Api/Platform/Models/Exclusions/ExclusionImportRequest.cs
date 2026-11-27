using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>The exclusion import file to upload (<c>POST exclusions/import</c>, multipart).</summary>
public sealed class ExclusionImportRequest : TenableMultipartRequest
{
	/// <summary>The exclusion import file, in the format Tenable documents for imports (<c>file</c>).</summary>
	[JsonPropertyName("file")]
	public required TenableFile File { get; init; }
}
