using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A Container Security search or count (<c>POST .../search</c>, <c>POST .../search/count</c>).</summary>
public sealed class SearchRequest : QueryRequestBase
{
	/// <summary>The sort order (<c>sort</c>); counts ignore it.</summary>
	[JsonPropertyName("sort")]
	[JsonPropertyOrder(1)]
	public IReadOnlyList<QuerySort>? Sort { get; init; }
}
