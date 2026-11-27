using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The body shared by Container Security searches, counts and exports.</summary>
public abstract class QueryRequestBase
{
	/// <summary>The fields to return (<c>fields</c>); <see langword="null"/> for the defaults.</summary>
	[JsonPropertyName("fields")]
	public IReadOnlyList<string>? Fields { get; init; }

	/// <summary>The filter the results must match (<c>filter</c>); <see langword="null"/> for everything.</summary>
	[JsonPropertyName("filter")]
	public QueryFilter? Filter { get; init; }

	/// <summary>The most results to return (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>
	/// The cursor of the page to return (<c>next</c>), from the previous page's <see cref="SearchPagination.Next"/>;
	/// <see langword="null"/> for the first page.
	/// </summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }
}
