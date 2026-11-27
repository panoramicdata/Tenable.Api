using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>One sort key of a Container Security search.</summary>
public sealed class QuerySort
{
	/// <summary>The field to sort by (<c>property</c>).</summary>
	[JsonPropertyName("property")]
	public string? Property { get; init; }

	/// <summary>The direction (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public SortOrder? Order { get; init; }
}
