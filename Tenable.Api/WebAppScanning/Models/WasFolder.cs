using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Web App Scanning folder.</summary>
public sealed class WasFolder
{
	/// <summary>The UUID of the folder (<c>folder_id</c>).</summary>
	[JsonPropertyName("folder_id")]
	public Guid? FolderId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
