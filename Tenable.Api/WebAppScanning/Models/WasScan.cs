using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Web App Scanning scan.</summary>
public sealed class WasScan
{
	/// <summary>The UUID of the scan (<c>scan_id</c>).</summary>
	[JsonPropertyName("scan_id")]
	public Guid? ScanId { get; init; }

	/// <summary>The UUID of the parent scan of a multi-target scan (<c>parent_id</c>).</summary>
	[JsonPropertyName("parent_id")]
	public Guid? ParentId { get; init; }

	/// <summary>The UUID of the asset scanned (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public Guid? AssetId { get; init; }

	/// <summary>The UUID of the user who created the scan (<c>user_id</c>).</summary>
	[JsonPropertyName("user_id")]
	public Guid? UserId { get; init; }

	/// <summary>The UUID of the scan configuration (<c>config_id</c>).</summary>
	[JsonPropertyName("config_id")]
	public Guid? ConfigId { get; init; }

	/// <summary>The URI of the application (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }

	/// <summary>The name of the template the configuration derives from (<c>template_name</c>).</summary>
	[JsonPropertyName("template_name")]
	public string? TemplateName { get; init; }

	/// <summary>The requested action, <c>start</c> or <c>stop</c> (<c>requested_action</c>).</summary>
	[JsonPropertyName("requested_action")]
	public string? RequestedAction { get; init; }

	/// <summary>The status, such as <c>running</c> or <c>completed</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>Summary statistics (<c>metadata</c>).</summary>
	[JsonPropertyName("metadata")]
	public WasScanMetadata? Metadata { get; init; }

	/// <summary>The scanner that ran the scan (<c>scanner</c>).</summary>
	[JsonPropertyName("scanner")]
	public WasScanner? Scanner { get; init; }

	/// <summary>The notes the scan recorded (<c>notes</c>).</summary>
	[JsonPropertyName("notes")]
	public IReadOnlyList<JsonElement> Notes { get; init; } = [];

	/// <summary>When the scan was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the scan status last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When the scan started (<c>started_at</c>).</summary>
	[JsonPropertyName("started_at")]
	public DateTimeOffset? StartedAt { get; init; }

	/// <summary>When the scan finished (<c>finalized_at</c>).</summary>
	[JsonPropertyName("finalized_at")]
	public DateTimeOffset? FinalizedAt { get; init; }
}
