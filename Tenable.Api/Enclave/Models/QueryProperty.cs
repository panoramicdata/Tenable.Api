using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A property a Container Security query can filter on.</summary>
public sealed class QueryProperty
{
	/// <summary>The property name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The value type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The value format (<c>format</c>).</summary>
	[JsonPropertyName("format")]
	public string? Format { get; init; }

	/// <summary>Whether results can be sorted by it (<c>sortable</c>).</summary>
	[JsonPropertyName("sortable")]
	public bool? Sortable { get; init; }

	/// <summary>The operators it accepts (<c>operators</c>).</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<QueryOperator> Operators { get; init; } = [];
}
