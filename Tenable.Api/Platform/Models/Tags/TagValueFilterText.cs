using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The filter of a dynamic tag value, as Tenable returns it.</summary>
public sealed class TagValueFilterText
{
	/// <summary>The asset filter, as JSON text (<c>asset</c>), such as <c>{"and":[{"field":"operating_system",...}]}</c>.</summary>
	[JsonPropertyName("asset")]
	public string? Asset { get; init; }
}
