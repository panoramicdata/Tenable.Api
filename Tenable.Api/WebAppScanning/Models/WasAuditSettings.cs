using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The elements a scan audits.</summary>
public sealed class WasAuditSettings
{
	/// <summary>Forms (<c>forms</c>).</summary>
	[JsonPropertyName("forms")]
	public bool? Forms { get; init; }

	/// <summary>Cookies (<c>cookies</c>).</summary>
	[JsonPropertyName("cookies")]
	public bool? Cookies { get; init; }

	/// <summary>Input and button groups tied to JavaScript (<c>ui_forms</c>).</summary>
	[JsonPropertyName("ui_forms")]
	public bool? UiForms { get; init; }

	/// <summary>Orphan inputs with DOM events (<c>ui_inputs</c>).</summary>
	[JsonPropertyName("ui_inputs")]
	public bool? UiInputs { get; init; }

	/// <summary>Headers (<c>headers</c>).</summary>
	[JsonPropertyName("headers")]
	public bool? Headers { get; init; }

	/// <summary>Links and their query parameters (<c>links</c>).</summary>
	[JsonPropertyName("links")]
	public bool? Links { get; init; }

	/// <summary>Extensive fuzzing of parameter names (<c>parameter_names</c>).</summary>
	[JsonPropertyName("parameter_names")]
	public bool? ParameterNames { get; init; }

	/// <summary>Extensive fuzzing of parameter values (<c>parameter_values</c>).</summary>
	[JsonPropertyName("parameter_values")]
	public bool? ParameterValues { get; init; }

	/// <summary>JSON request bodies (<c>jsons</c>).</summary>
	[JsonPropertyName("jsons")]
	public bool? Jsons { get; init; }

	/// <summary>XML request bodies (<c>xmls</c>).</summary>
	[JsonPropertyName("xmls")]
	public bool? Xmls { get; init; }

	/// <summary>Cookies, extensively (<c>cookies_extensively</c>).</summary>
	[JsonPropertyName("cookies_extensively")]
	public bool? CookiesExtensively { get; init; }

	/// <summary>Testing parameters with raw payloads (<c>with_raw_payloads</c>).</summary>
	[JsonPropertyName("with_raw_payloads")]
	public bool? WithRawPayloads { get; init; }

	/// <summary>Testing with both GET and POST (<c>with_both_http_methods</c>).</summary>
	[JsonPropertyName("with_both_http_methods")]
	public bool? WithBothHttpMethods { get; init; }

	/// <summary>Testing parameters that do not exist (<c>with_extra_parameter</c>).</summary>
	[JsonPropertyName("with_extra_parameter")]
	public bool? WithExtraParameter { get; init; }

	/// <summary>URL rewrite path parameters (<c>path_parameters</c>).</summary>
	[JsonPropertyName("path_parameters")]
	public bool? PathParameters { get; init; }

	/// <summary>URL paths (<c>paths</c>).</summary>
	[JsonPropertyName("paths")]
	public bool? Paths { get; init; }

	/// <summary>The attack vector patterns to include; all when empty (<c>include_vector_patterns</c>).</summary>
	[JsonPropertyName("include_vector_patterns")]
	public IReadOnlyList<string>? IncludeVectorPatterns { get; init; }
}
