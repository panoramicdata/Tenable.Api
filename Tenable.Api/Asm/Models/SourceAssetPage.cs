using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An ASM source with one page of its assets (<c>POST source/{id}</c>).</summary>
public sealed class SourceAssetPage : AssetPage
{
	/// <summary>The source ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The keyword the source was added with (<c>keyword</c>).</summary>
	[JsonPropertyName("keyword")]
	public string? Keyword { get; init; }

	/// <summary>The source type (<c>search_type</c>), such as <c>domain</c> or <c>ip</c>.</summary>
	[JsonPropertyName("search_type")]
	public string? SearchType { get; init; }

	/// <summary>How many results the source has (<c>results_count</c>).</summary>
	[JsonPropertyName("results_count")]
	public int? ResultsCount { get; init; }

	/// <summary>How many results were fetched (<c>results_fetched</c>).</summary>
	[JsonPropertyName("results_fetched")]
	public int? ResultsFetched { get; init; }

	/// <summary>Legacy search parameters (<c>searchparams</c>).</summary>
	[JsonPropertyName("searchparams")]
	public string? SearchParams { get; init; }

	/// <summary>The source's data date (<c>dbdate</c>).</summary>
	[JsonPropertyName("dbdate")]
	public long? DbDate { get; init; }

	/// <summary>Whether the source's assets are resolved to their current IP address on every extraction (<c>is_elastic</c>).</summary>
	[JsonPropertyName("is_elastic")]
	public bool? IsElastic { get; init; }

	/// <summary>How many assets match, omitted when paging with <c>after</c> (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }

	/// <summary>How many matching assets are archived (<c>hiddenCount</c>).</summary>
	[JsonPropertyName("hiddenCount")]
	public long? HiddenCount { get; init; }
}
