using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>A sort applied to a Platform list.</summary>
public sealed class ListSort
{
	/// <summary>The field (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The direction (<c>order</c>): <c>asc</c> or <c>desc</c>.</summary>
	[JsonPropertyName("order")]
	public string? Order { get; init; }
}
