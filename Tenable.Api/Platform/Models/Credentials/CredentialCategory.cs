using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A category of credential types, such as <c>Cloud Services</c>.</summary>
public sealed class CredentialCategory
{
	/// <summary>The category's system name (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The category's display name (<c>category</c>).</summary>
	[JsonPropertyName("category")]
	public string? Category { get; init; }

	/// <summary>Whether the user interface shows the category expanded (<c>default_expand</c>).</summary>
	[JsonPropertyName("default_expand")]
	public bool? DefaultExpand { get; init; }

	/// <summary>The credential types (<c>types</c>).</summary>
	[JsonPropertyName("types")]
	public IReadOnlyList<CredentialType> Types { get; init; } = [];
}
