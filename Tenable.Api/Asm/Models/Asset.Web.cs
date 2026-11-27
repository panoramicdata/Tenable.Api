using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <content>What the asset serves over HTTP, its screenshot and its WordPress scan (<c>own_body.*</c>, <c>own_header.*</c>, <c>screenshot.*</c>, <c>wpscan.*</c>).</content>
public sealed partial class Asset
{
	/// <summary>Length of the content served by the Asset in bytes (<c>own_body.contentlength</c>).</summary>
	[JsonPropertyName("own_body.contentlength")]
	public long? BodyContentLength { get; init; }

	/// <summary>Raw response body returned by the Asset (<c>own_body.html</c>).</summary>
	[JsonPropertyName("own_body.html")]
	public string? BodyHtml { get; init; }

	/// <summary>Canonical URL found in the HTML body returned by the Asset (<c>own_body.canonical</c>).</summary>
	[JsonPropertyName("own_body.canonical")]
	public string? BodyCanonicalUrl { get; init; }

	/// <summary>The type of content served by the Asset (<c>own_header.content-type</c>).</summary>
	[JsonPropertyName("own_header.content-type")]
	public string? HeaderContentType { get; init; }

	/// <summary>The language of content served by the Asset (<c>own_header.content-language</c>).</summary>
	[JsonPropertyName("own_header.content-language")]
	public string? HeaderContentLanguage { get; init; }

	/// <summary>Names of HTTP headers set by the Asset (<c>own_header.names</c>).</summary>
	[JsonPropertyName("own_header.names")]
	public IReadOnlyList<string> HeaderNames { get; init; } = [];

	/// <summary>Names of HTTP security headers set by the Asset (<c>own_header.secnames</c>).</summary>
	[JsonPropertyName("own_header.secnames")]
	public IReadOnlyList<string> SecurityHeaderNames { get; init; } = [];

	/// <summary>HTTP status code returned by the Asset (<c>own_header.responsecode</c>).</summary>
	[JsonPropertyName("own_header.responsecode")]
	public int? HeaderResponseCode { get; init; }

	/// <summary>Web server running on the Asset based on HTTP response headers (<c>own_header.server</c>).</summary>
	[JsonPropertyName("own_header.server")]
	public string? HeaderServer { get; init; }

	/// <summary>Whether the Asset sets cookies or not (<c>own_header.setsCookies</c>).</summary>
	[JsonPropertyName("own_header.setsCookies")]
	public bool? HeaderSetsCookies { get; init; }

	/// <summary>The value of HTTP header Vary set by the Asset (<c>own_header.vary</c>).</summary>
	[JsonPropertyName("own_header.vary")]
	public string? HeaderVary { get; init; }

	/// <summary>HTTP header values returned by the Asset (<c>own_header.values</c>).</summary>
	[JsonPropertyName("own_header.values")]
	public IReadOnlyList<string> HeaderValues { get; init; } = [];

	/// <summary>HTTP security header values returned by the Asset (<c>own_header.secvalues</c>).</summary>
	[JsonPropertyName("own_header.secvalues")]
	public IReadOnlyList<string> SecurityHeaderValues { get; init; } = [];

	/// <summary>Raw final response body returned by the Asset (<c>screenshot.finalhtml</c>).</summary>
	[JsonPropertyName("screenshot.finalhtml")]
	public string? ScreenshotFinalHtml { get; init; }

	/// <summary>The final URL the Asset redirects to (<c>screenshot.finalurl</c>).</summary>
	[JsonPropertyName("screenshot.finalurl")]
	public string? ScreenshotFinalUrl { get; init; }

	/// <summary>The response code returned from the final URL the Asset redirects to (<c>screenshot.final_response_code</c>).</summary>
	[JsonPropertyName("screenshot.final_response_code")]
	public int? ScreenshotFinalResponseCode { get; init; }

	/// <summary>URL of a screenshot taken of the Asset (<c>screenshot.screenshot</c>).</summary>
	[JsonPropertyName("screenshot.screenshot")]
	public string? ScreenshotUrl { get; init; }

	/// <summary>The chain of HTTP or client-side redirects that led to the final URL (<c>screenshot.redirect_chain</c>).</summary>
	[JsonPropertyName("screenshot.redirect_chain")]
	public IReadOnlyList<string> ScreenshotRedirectChain { get; init; } = [];

	/// <summary>WPScan Vulnerability Database IDs (<c>wpscan.vulnerabilities</c>).</summary>
	[JsonPropertyName("wpscan.vulnerabilities")]
	public IReadOnlyList<string> WpScanVulnerabilities { get; init; } = [];

	/// <summary>Wordpress plugin IDs found through scraping (<c>wpscan.plugins</c>).</summary>
	[JsonPropertyName("wpscan.plugins")]
	public IReadOnlyList<string> WpScanPlugins { get; init; } = [];

	/// <summary>Wordpress core version (<c>wpscan.wpversion</c>).</summary>
	[JsonPropertyName("wpscan.wpversion")]
	public string? WpScanWordPressVersion { get; init; }
}
