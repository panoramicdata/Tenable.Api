using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The editable settings of the current ASM inventory (<c>PATCH inventory/current</c>); unset fields are unchanged.</summary>
public sealed class InventorySettings
{
	/// <summary>The name, up to 255 characters (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>1 to enable source suggestions, 0 to disable them (<c>source_suggestions</c>).</summary>
	[JsonPropertyName("source_suggestions")]
	public int? SourceSuggestions { get; init; }

	/// <summary>The subdomain enumeration wordlist, up to 60 characters (<c>enumeration_wordlist</c>).</summary>
	[JsonPropertyName("enumeration_wordlist")]
	public string? EnumerationWordlist { get; init; }
}
