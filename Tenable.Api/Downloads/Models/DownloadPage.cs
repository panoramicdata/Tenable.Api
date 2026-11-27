using System.Text.Json.Serialization;

namespace Tenable.Api.Downloads.Models;

/// <summary>A Tenable product download page.</summary>
public sealed class DownloadPage
{
	/// <summary>The product name (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; }

	/// <summary>The page slug (<c>page_slug</c>), such as <c>nessus</c>.</summary>
	[JsonPropertyName("page_slug")]
	public string? Slug { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The URL that lists the page's files (<c>files_index_url</c>).</summary>
	[JsonPropertyName("files_index_url")]
	public string? FilesIndexUrl { get; init; }
}
