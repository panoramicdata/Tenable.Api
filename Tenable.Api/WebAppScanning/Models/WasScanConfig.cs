using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Web App Scanning scan configuration.</summary>
public sealed class WasScanConfig : WasScanConfigFields
{
	/// <summary>The UUID of the configuration (<c>config_id</c>).</summary>
	[JsonPropertyName("config_id")]
	public Guid? ConfigId { get; init; }

	/// <summary>The UUID of your Web App Scanning instance (<c>container_id</c>).</summary>
	[JsonPropertyName("container_id")]
	public string? ContainerId { get; init; }

	/// <summary>The UUID of the owner (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public Guid? OwnerId { get; init; }

	/// <summary>The UUID of the Tenable-provided template the configuration derives from (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public Guid? TemplateId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The absolute URLs scanned (<c>targets</c>).</summary>
	[JsonPropertyName("targets")]
	public IReadOnlyList<string> Targets { get; init; } = [];

	/// <summary>The scanner or scanner group the configuration scans with (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public int? ScannerId { get; init; }

	/// <summary>The folder holding the configuration (<c>folder</c>).</summary>
	[JsonPropertyName("folder")]
	public WasFolder? Folder { get; init; }

	/// <summary>Whether the configuration is in the Trash folder (<c>in_trash</c>).</summary>
	[JsonPropertyName("in_trash")]
	public bool? InTrash { get; init; }

	/// <summary>The permission level of users not given one explicitly, such as <c>no_access</c> (<c>default_permissions</c>).</summary>
	[JsonPropertyName("default_permissions")]
	public string? DefaultPermissions { get; init; }

	/// <summary>Whether this is a remediation scan configuration (<c>in_remediation</c>).</summary>
	[JsonPropertyName("in_remediation")]
	public bool? InRemediation { get; init; }

	/// <summary>When the configuration was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the configuration was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
