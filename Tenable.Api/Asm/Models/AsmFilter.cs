using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>
/// One ASM asset filter (<c>FilterItem</c>), shared by every endpoint that selects assets: a leaf with
/// <see cref="Column"/>, <see cref="Type"/> and <see cref="Value"/>, or a group with <see cref="And"/> or <see cref="Or"/>.
/// </summary>
public sealed class AsmFilter
{
	/// <summary>The asset property to filter on (<c>column</c>), such as <c>bd.original_hostname</c>.</summary>
	[JsonPropertyName("column")]
	public string? Column { get; init; }

	/// <summary>The comparison (<c>type</c>), such as <c>contains</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The value to compare with (<c>value</c>); dates in ISO 8601.</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>
	/// The unit of a relative date value (<c>endLabel</c>), such as <c>days ago</c> with <see cref="Value"/> <c>2</c>.
	/// </summary>
	[JsonPropertyName("endLabel")]
	public string? EndLabel { get; init; }

	/// <summary>Filters that must all match (<c>and</c>).</summary>
	[JsonPropertyName("and")]
	public IReadOnlyList<AsmFilter>? And { get; init; }

	/// <summary>Filters of which one must match (<c>or</c>).</summary>
	[JsonPropertyName("or")]
	public IReadOnlyList<AsmFilter>? Or { get; init; }
}
