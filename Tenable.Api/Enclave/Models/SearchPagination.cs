using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The paging state of a Container Security search.</summary>
public sealed class SearchPagination
{
	/// <summary>How many results match (<c>total</c>), when counted.</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }

	/// <summary>The count the total exceeds (<c>total_exceeds</c>), when there are too many to count exactly.</summary>
	[JsonPropertyName("total_exceeds")]
	public long? TotalExceeds { get; init; }

	/// <summary>
	/// The cursor to pass as <see cref="QueryRequestBase.Next"/> for the next page (<c>next</c>); <see langword="null"/> on the
	/// last page.
	/// </summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }
}
