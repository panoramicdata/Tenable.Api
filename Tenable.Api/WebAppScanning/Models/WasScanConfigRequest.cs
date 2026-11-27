using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A scan configuration to create or upsert (<c>POST was/v2/configs</c>, <c>PUT was/v2/configs/{config_id}</c>).</summary>
public sealed class WasScanConfigRequest : WasScanConfigFields
{
	/// <summary>A unique name for the configuration (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The absolute URLs to scan (<c>targets</c>).</summary>
	[JsonPropertyName("targets")]
	public required IReadOnlyList<string> Targets { get; init; }

	/// <summary>The UUID of the owner (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public required Guid OwnerId { get; init; }

	/// <summary>The UUID of the Tenable-provided template (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public required Guid TemplateId { get; init; }

	/// <summary>The UUID of the folder to put the configuration in (<c>folder_id</c>).</summary>
	[JsonPropertyName("folder_id")]
	public Guid? FolderId { get; init; }

	/// <summary>The scanner or scanner group to scan with (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public int? ScannerId { get; init; }

	/// <summary>The permission level of users not given one explicitly (<c>default_permissions</c>).</summary>
	[JsonPropertyName("default_permissions")]
	public int? DefaultPermissions { get; init; }
}
