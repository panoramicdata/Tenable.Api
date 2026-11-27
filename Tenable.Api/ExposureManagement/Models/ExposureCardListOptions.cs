using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>GET api/v1/t1/exposure-view/cards</c>.</summary>
public sealed class ExposureCardListOptions
{
	/// <summary><see langword="true"/> for Tenable-provided cards only, <see langword="false"/> for custom cards only (<c>is_global_card</c>).</summary>
	[AliasAs("is_global_card")]
	public bool? IsGlobalCard { get; init; }

	/// <summary>Only cards whose name contains this text (<c>text_query</c>).</summary>
	[AliasAs("text_query")]
	public string? TextQuery { get; init; }

	/// <summary>The sort order, <c>asc</c> (Tenable's default) or <c>desc</c> (<c>sorting_order</c>).</summary>
	[AliasAs("sorting_order")]
	public string? SortingOrder { get; init; }

	/// <summary>How many cards to return, at most 25 (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>How many cards to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }
}
