using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A scan configuration as a search lists it, with its last scan.</summary>
public sealed class WasScanConfigSummary
{
	/// <summary>The UUID of the configuration (<c>config_id</c>).</summary>
	[JsonPropertyName("config_id")]
	public Guid? ConfigId { get; init; }

	/// <summary>The UUID of the owner (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public Guid? OwnerId { get; init; }

	/// <summary>The UUID of your Web App Scanning instance (<c>container_id</c>).</summary>
	[JsonPropertyName("container_id")]
	public string? ContainerId { get; init; }

	/// <summary>The UUID of the template the configuration derives from (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public Guid? TemplateId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The URL scanned (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }

	/// <summary>The number of targets (<c>target_count</c>).</summary>
	[JsonPropertyName("target_count")]
	public int? TargetCount { get; init; }

	/// <summary>Whether the configuration is shared (<c>is_shared</c>).</summary>
	[JsonPropertyName("is_shared")]
	public bool? IsShared { get; init; }

	/// <summary>Your permission level, such as <c>configure</c> (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public string? UserPermissions { get; init; }

	/// <summary>When scans run (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public WasSchedule? Schedule { get; init; }

	/// <summary>The last scan run with the configuration (<c>last_scan</c>).</summary>
	[JsonPropertyName("last_scan")]
	public WasScan? LastScan { get; init; }

	/// <summary>The user-defined template the configuration derives from (<c>user_template</c>).</summary>
	[JsonPropertyName("user_template")]
	public WasUserTemplateReference? UserTemplate { get; init; }

	/// <summary>When the configuration was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the configuration was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
