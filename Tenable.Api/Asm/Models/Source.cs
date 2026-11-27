using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An ASM source: a domain, IP range, ASN, TLD, keyword or cloud integration that feeds assets into the inventory.</summary>
public sealed class Source
{
	/// <summary>The source ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The keyword the source was added with (<c>keyword</c>).</summary>
	[JsonPropertyName("keyword")]
	public string? Keyword { get; init; }

	/// <summary>The source type (<c>search_type</c>): <c>keyword</c>, <c>domain</c>, <c>ip</c>, <c>iprange</c>, <c>moved</c>, <c>literal</c>, <c>cloudflare</c>, <c>aws</c>, <c>gcp</c>, <c>azure</c> or <c>asn</c>.</summary>
	[JsonPropertyName("search_type")]
	public string? SearchType { get; init; }

	/// <summary>Legacy search parameters (<c>searchparams</c>).</summary>
	[JsonPropertyName("searchparams")]
	public string? SearchParams { get; init; }

	/// <summary>The source's data date (<c>dbdate</c>).</summary>
	[JsonPropertyName("dbdate")]
	public long? DbDate { get; init; }

	/// <summary>How many results the source has (<c>results_count</c>).</summary>
	[JsonPropertyName("results_count")]
	public int? ResultsCount { get; init; }

	/// <summary>How many results were fetched (<c>results_fetched</c>).</summary>
	[JsonPropertyName("results_fetched")]
	public int? ResultsFetched { get; init; }

	/// <summary>The inventory of the source (<c>company_id</c>).</summary>
	[JsonPropertyName("company_id")]
	public int? InventoryId { get; init; }

	/// <summary>When the source was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the source was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When the source was deleted (<c>deleted_at</c>).</summary>
	[JsonPropertyName("deleted_at")]
	public DateTimeOffset? DeletedAt { get; init; }

	/// <summary>The URL of the source's screenshot (<c>screenshot</c>).</summary>
	[JsonPropertyName("screenshot")]
	public string? ScreenshotUrl { get; init; }

	/// <summary>Whether the source reached the licence limits (<c>limited_result</c>, sent as 0 or 1).</summary>
	[JsonPropertyName("limited_result")]
	public bool? LimitedResult { get; init; }

	/// <summary>How many TXT records were fetched (<c>txt_records_fetched</c>).</summary>
	[JsonPropertyName("txt_records_fetched")]
	public int? TxtRecordsFetched { get; init; }

	/// <summary>Whether the source's assets are resolved to their current IP address on every extraction (<c>is_elastic</c>).</summary>
	[JsonPropertyName("is_elastic")]
	public bool? IsElastic { get; init; }
}
