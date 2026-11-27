using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A user-defined Web App Scanning template.</summary>
public sealed class WasUserTemplate : WasUserTemplateFields
{
	/// <summary>The UUID of the template (<c>user_template_id</c>).</summary>
	[JsonPropertyName("user_template_id")]
	public Guid? UserTemplateId { get; init; }

	/// <summary>The UUID of your Web App Scanning instance (<c>container_id</c>).</summary>
	[JsonPropertyName("container_id")]
	public string? ContainerId { get; init; }

	/// <summary>The UUID of the Tenable-provided template it is based on (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public Guid? TemplateId { get; init; }

	/// <summary>The name of that template, such as <c>Basic Scan</c> (<c>template_name</c>).</summary>
	[JsonPropertyName("template_name")]
	public string? TemplateName { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The UUID of the owner (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public Guid? OwnerId { get; init; }

	/// <summary>Your permission level (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public string? UserPermissions { get; init; }

	/// <summary>Whether the template is shared (<c>is_shared</c>).</summary>
	[JsonPropertyName("is_shared")]
	public bool? IsShared { get; init; }

	/// <summary>Additional properties as key-value pairs (<c>additional_properties</c>).</summary>
	[JsonPropertyName("additional_properties")]
	public JsonElement? AdditionalProperties { get; init; }

	/// <summary>When the template was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the template was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
