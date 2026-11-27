using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A user-defined template, by ID and name.</summary>
public sealed class WasUserTemplateReference
{
	/// <summary>The UUID of the template (<c>user_template_id</c>).</summary>
	[JsonPropertyName("user_template_id")]
	public Guid? UserTemplateId { get; init; }

	/// <summary>The name of the template (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
