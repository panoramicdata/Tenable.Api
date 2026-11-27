using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The URLs and files a scan includes or excludes.</summary>
public sealed class WasScopeSettings
{
	/// <summary>How found URLs are handled: <c>all</c>, <c>paths</c>, <c>children</c> or <c>urls</c> (<c>option</c>).</summary>
	[JsonPropertyName("option")]
	public string? Option { get; init; }

	/// <summary>The URLs to include (<c>urls</c>).</summary>
	[JsonPropertyName("urls")]
	public IReadOnlyList<string>? Urls { get; init; }

	/// <summary>The file extensions to exclude (<c>exclude_file_extensions</c>).</summary>
	[JsonPropertyName("exclude_file_extensions")]
	public IReadOnlyList<string>? ExcludeFileExtensions { get; init; }

	/// <summary>The URL path regular expressions to exclude (<c>exclude_path_patterns</c>).</summary>
	[JsonPropertyName("exclude_path_patterns")]
	public IReadOnlyList<string>? ExcludePathPatterns { get; init; }

	/// <summary>The deepest nesting of DOM elements to crawl (<c>dom_depth_limit</c>).</summary>
	[JsonPropertyName("dom_depth_limit")]
	public int? DomDepthLimit { get; init; }

	/// <summary>The deepest sub-directory level to crawl (<c>directory_depth_limit</c>).</summary>
	[JsonPropertyName("directory_depth_limit")]
	public int? DirectoryDepthLimit { get; init; }

	/// <summary>The most unique URLs to crawl (<c>page_limit</c>).</summary>
	[JsonPropertyName("page_limit")]
	public int? PageLimit { get; init; }

	/// <summary>The number of redundant paths to assess (<c>auto_redundant_paths</c>).</summary>
	[JsonPropertyName("auto_redundant_paths")]
	public int? AutoRedundantPaths { get; init; }

	/// <summary>Whether to crawl further URL paths rather than only the URLs as given (<c>decompose_paths</c>).</summary>
	[JsonPropertyName("decompose_paths")]
	public bool? DecomposePaths { get; init; }

	/// <summary>Whether to exclude binary responses (<c>exclude_binaries</c>).</summary>
	[JsonPropertyName("exclude_binaries")]
	public bool? ExcludeBinaries { get; init; }

	/// <summary>Whether to skip pages similar to ones already scanned (<c>deduplicate_pages</c>).</summary>
	[JsonPropertyName("deduplicate_pages")]
	public bool? DeduplicatePages { get; init; }

	/// <summary>A Selenium crawl script (<c>crawl_script</c>).</summary>
	[JsonPropertyName("crawl_script")]
	public JsonElement? CrawlScript { get; init; }

	/// <summary>The name of the crawl script, ending <c>.side</c> (<c>crawl_script_filename</c>).</summary>
	[JsonPropertyName("crawl_script_filename")]
	public string? CrawlScriptFileName { get; init; }

	/// <summary>A Base64-encoded OpenAPI file describing the API to scan (<c>openapi_file</c>).</summary>
	[JsonPropertyName("openapi_file")]
	public string? OpenApiFile { get; init; }

	/// <summary>The name of the OpenAPI file (<c>openapi_filename</c>).</summary>
	[JsonPropertyName("openapi_filename")]
	public string? OpenApiFileName { get; init; }

	/// <summary>The URL of an OpenAPI file (<c>openapi_file_url</c>).</summary>
	[JsonPropertyName("openapi_file_url")]
	public string? OpenApiFileUrl { get; init; }

	/// <summary>A Base64-encoded GraphQL SDL file (<c>graphql_file</c>).</summary>
	[JsonPropertyName("graphql_file")]
	public string? GraphQLFile { get; init; }

	/// <summary>The name of the GraphQL file (<c>graphql_filename</c>).</summary>
	[JsonPropertyName("graphql_filename")]
	public string? GraphQLFileName { get; init; }

	/// <summary>The URL of a GraphQL SDL file (<c>graphql_file_url</c>).</summary>
	[JsonPropertyName("graphql_file_url")]
	public string? GraphQLFileUrl { get; init; }

	/// <summary>Whether to discover the GraphQL schema by introspection (<c>graphql_introspection</c>).</summary>
	[JsonPropertyName("graphql_introspection")]
	public bool? GraphQLIntrospection { get; init; }

	/// <summary>A Base64-encoded WSDL 1.1 file (<c>soap_file</c>).</summary>
	[JsonPropertyName("soap_file")]
	public string? SoapFile { get; init; }

	/// <summary>The name of the WSDL file (<c>soap_filename</c>).</summary>
	[JsonPropertyName("soap_filename")]
	public string? SoapFileName { get; init; }

	/// <summary>The URL of a WSDL 1.1 file (<c>soap_file_url</c>).</summary>
	[JsonPropertyName("soap_file_url")]
	public string? SoapFileUrl { get; init; }
}
