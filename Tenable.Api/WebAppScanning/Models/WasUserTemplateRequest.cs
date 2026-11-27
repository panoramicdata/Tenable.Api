using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The new definition of a user-defined template (<c>PUT was/v2/user-templates/{user_template_id}</c>).</summary>
/// <remarks>
/// Tenable ignores properties sent as <see langword="null"/>, which this library leaves out.
/// </remarks>
public sealed class WasUserTemplateRequest : WasUserTemplateFields
{
	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The UUID of the owner (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public required Guid OwnerId { get; init; }

	/// <summary>The UUID of the Tenable-provided template it is based on (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public required Guid TemplateId { get; init; }
}
