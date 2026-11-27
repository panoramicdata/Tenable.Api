using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>What a Container Security query type can be filtered and sorted by.</summary>
public sealed class QueryTypeDefinition
{
	/// <summary>The type name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The properties, with their operators (<c>properties</c>).</summary>
	[JsonPropertyName("properties")]
	public IReadOnlyList<QueryProperty> Properties { get; init; } = [];

	/// <summary>Names that stand for several properties (<c>aliases</c>).</summary>
	[JsonPropertyName("aliases")]
	public IReadOnlyList<QueryAlias> Aliases { get; init; } = [];
}
