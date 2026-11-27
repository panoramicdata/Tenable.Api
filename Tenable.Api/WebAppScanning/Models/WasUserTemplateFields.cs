using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The properties a user-defined template has both when it is written and when it is read.</summary>
public abstract class WasUserTemplateFields
{
	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The permission level of users not given one explicitly, such as <c>no_access</c> (<c>default_permissions</c>).</summary>
	[JsonPropertyName("default_permissions")]
	public string? DefaultPermissions { get; init; }

	/// <summary>Where results show: <c>private</c> or <c>dashboard</c> (<c>results_visibility</c>).</summary>
	[JsonPropertyName("results_visibility")]
	public string? ResultsVisibility { get; init; }

	/// <summary>The permissions of users and groups (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<WasPermissionGrant>? Permissions { get; init; }

	/// <summary>The scan settings (<c>settings</c>).</summary>
	[JsonPropertyName("settings")]
	public WasScanSettings? Settings { get; init; }
}
