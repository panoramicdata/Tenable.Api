using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Paging;

/// <summary>One sort key of a Platform list page.</summary>
public sealed class ListSort
{
	/// <summary>The property sorted by (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The direction (<c>order</c>): <c>asc</c> or <c>desc</c>.</summary>
	[JsonPropertyName("order")]
	public string? Order { get; init; }
}
