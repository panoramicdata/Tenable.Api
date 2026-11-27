using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The HTTP request settings of a scan.</summary>
public sealed class WasHttpSettings
{
	/// <summary>The largest response audited, in bytes (<c>response_max_size</c>).</summary>
	[JsonPropertyName("response_max_size")]
	public long? ResponseMaxSize { get; init; }

	/// <summary>The most redirects followed (<c>request_redirect_limit</c>).</summary>
	[JsonPropertyName("request_redirect_limit")]
	public int? RequestRedirectLimit { get; init; }

	/// <summary>The user agent sent (<c>user_agent</c>).</summary>
	[JsonPropertyName("user_agent")]
	public string? UserAgent { get; init; }

	/// <summary>Whether to send the custom user agent (<c>custom_user_agent</c>).</summary>
	[JsonPropertyName("custom_user_agent")]
	public bool? CustomUserAgent { get; init; }

	/// <summary>Extra headers sent with each request (<c>request_headers</c>).</summary>
	[JsonPropertyName("request_headers")]
	public IReadOnlyDictionary<string, string>? RequestHeaders { get; init; }

	/// <summary>The most concurrent connections (<c>request_concurrency</c>).</summary>
	[JsonPropertyName("request_concurrency")]
	public int? RequestConcurrency { get; init; }

	/// <summary>The request timeout, in milliseconds (<c>request_timeout</c>).</summary>
	[JsonPropertyName("request_timeout")]
	public int? RequestTimeout { get; init; }

	/// <summary>Whether to send the <c>X-Tenable-Was-Scan-Id</c> header (<c>include_scan_id</c>).</summary>
	[JsonPropertyName("include_scan_id")]
	public bool? IncludeScanId { get; init; }
}
