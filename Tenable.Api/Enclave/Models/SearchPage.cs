using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>One page of Container Security search results.</summary>
/// <typeparam name="T">The result type.</typeparam>
public sealed class SearchPage<T>
{
	/// <summary>The results (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<T> Items { get; init; } = [];

	/// <summary>The totals and the next page's cursor (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public SearchPagination? Pagination { get; init; }
}
