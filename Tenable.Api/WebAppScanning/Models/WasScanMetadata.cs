using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>Summary statistics of a Web App Scanning scan.</summary>
public sealed class WasScanMetadata
{
	/// <summary>URLs queued (<c>queued_urls</c>).</summary>
	[JsonPropertyName("queued_urls")]
	public int? QueuedUrls { get; init; }

	/// <summary>URLs crawled (<c>crawled_urls</c>).</summary>
	[JsonPropertyName("crawled_urls")]
	public int? CrawledUrls { get; init; }

	/// <summary>URLs found (<c>found_urls</c>).</summary>
	[JsonPropertyName("found_urls")]
	public int? FoundUrls { get; init; }

	/// <summary>URLs audited (<c>audited_urls</c>).</summary>
	[JsonPropertyName("audited_urls")]
	public int? AuditedUrls { get; init; }

	/// <summary>Pages queued (<c>queued_pages</c>).</summary>
	[JsonPropertyName("queued_pages")]
	public int? QueuedPages { get; init; }

	/// <summary>Pages audited (<c>audited_pages</c>).</summary>
	[JsonPropertyName("audited_pages")]
	public int? AuditedPages { get; init; }

	/// <summary>Requests made (<c>request_count</c>).</summary>
	[JsonPropertyName("request_count")]
	public int? RequestCount { get; init; }

	/// <summary>The average response time, in milliseconds (<c>response_time</c>).</summary>
	[JsonPropertyName("response_time")]
	public int? ResponseTime { get; init; }

	/// <summary>Finished child scans of a multi-target scan (<c>finalized_children</c>).</summary>
	[JsonPropertyName("finalized_children")]
	public int? FinalizedChildren { get; init; }

	/// <summary>Child scans of a multi-target scan (<c>total_children</c>).</summary>
	[JsonPropertyName("total_children")]
	public int? TotalChildren { get; init; }

	/// <summary>The status of the scan (<c>scan_status</c>).</summary>
	[JsonPropertyName("scan_status")]
	public string? ScanStatus { get; init; }
}
