using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The folder to move a scan configuration to (<c>PATCH was/v2/configs/{config_id}</c>).</summary>
public sealed class WasConfigMoveRequest
{
	/// <summary>The name of the folder (<c>folder_name</c>).</summary>
	[JsonPropertyName("folder_name")]
	public required string FolderName { get; init; }
}
