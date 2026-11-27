using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates a Google Cloud key with Workload Identity Federation (<c>POST business/gcp-keys/keyless</c>).</summary>
public sealed class GcpKeylessKeyCreateRequest : TenableMultipartRequest
{
	/// <summary>The Workload Identity Federation credential configuration, a JSON file (<c>file</c>).</summary>
	[JsonPropertyName("file")]
	public required TenableFile File { get; init; }

	/// <summary>The key name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
