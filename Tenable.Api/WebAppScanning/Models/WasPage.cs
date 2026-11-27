using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A page of Web App Scanning records.</summary>
/// <typeparam name="T">The type of record.</typeparam>
public sealed class WasPage<T>
{
	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public WasPagination? Pagination { get; init; }

	/// <summary>The records (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<T> Items { get; init; } = [];
}
