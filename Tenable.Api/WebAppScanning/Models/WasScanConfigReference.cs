using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The identifiers of a scan configuration that is being created or updated.</summary>
public sealed class WasScanConfigReference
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

	/// <summary>The UUID of the Tenable-provided template (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public Guid? TemplateId { get; init; }

	/// <summary>The UUID of the user-defined template (<c>user_template_id</c>).</summary>
	[JsonPropertyName("user_template_id")]
	public Guid? UserTemplateId { get; init; }
}
