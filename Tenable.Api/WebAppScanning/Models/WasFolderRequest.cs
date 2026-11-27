using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The name of a folder to create or rename.</summary>
public sealed class WasFolderRequest
{
	/// <summary>The name: letters, numbers, underscores, hyphens and spaces (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
