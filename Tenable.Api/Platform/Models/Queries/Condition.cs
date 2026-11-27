using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>One condition of a <see cref="ConditionGroup"/>.</summary>
public sealed class Condition
{
	/// <summary>The property to test (<c>property</c>), such as <c>definition.cve</c> or <c>ipv4</c>.</summary>
	[JsonPropertyName("property")]
	public string? Property { get; init; }

	/// <summary>The comparison (<c>operator</c>), such as <c>eq</c> or <c>match</c>.</summary>
	[JsonPropertyName("operator")]
	public string? Operator { get; init; }

	/// <summary>The value (<c>value</c>): a string, a number or a list of them.</summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }
}
