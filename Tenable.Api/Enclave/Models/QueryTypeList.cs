using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The Container Security query types (<c>GET public/consec/api/v1/query/types</c>).</summary>
public sealed class QueryTypeList
{
	/// <summary>The types (<c>types</c>).</summary>
	[JsonPropertyName("types")]
	public IReadOnlyList<QueryType> Types { get; init; } = [];
}
