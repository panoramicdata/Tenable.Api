using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>
/// A Container Security search or export filter: a condition with <see cref="Property"/>, <see cref="Operator"/> and
/// <see cref="Value"/>, or a group with <see cref="And"/>, <see cref="Or"/> or <see cref="Not"/>.
/// </summary>
public sealed class QueryFilter
{
	/// <summary>
	/// The property to test (<c>property</c>), such as <c>name</c> or <c>severity</c>; exports prefix it (<c>image.asset_id</c>,
	/// <c>tvdb.plugin_id</c>). <see cref="Interfaces.IEnclaveQueries"/> lists each grid's properties and operators.
	/// </summary>
	[JsonPropertyName("property")]
	public string? Property { get; init; }

	/// <summary>
	/// The comparison (<c>operator</c>): <c>eq</c>, <c>neq</c>, <c>gt</c>, <c>gte</c>, <c>lt</c>, <c>lte</c>, <c>exists</c>,
	/// <c>nexists</c>, <c>wc</c>, <c>nwc</c>, <c>match</c> or <c>between</c>.
	/// </summary>
	[JsonPropertyName("operator")]
	public string? Operator { get; init; }

	/// <summary>The value to compare with (<c>value</c>): a string, number, boolean, or a list of strings or numbers.</summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }

	/// <summary>Filters that must all match (<c>and</c>).</summary>
	[JsonPropertyName("and")]
	public IReadOnlyList<QueryFilter>? And { get; init; }

	/// <summary>Filters of which one must match (<c>or</c>).</summary>
	[JsonPropertyName("or")]
	public IReadOnlyList<QueryFilter>? Or { get; init; }

	/// <summary>A filter that must not match (<c>not</c>).</summary>
	[JsonPropertyName("not")]
	public QueryFilter? Not { get; init; }
}
