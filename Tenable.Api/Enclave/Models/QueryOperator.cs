using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>An operator a Container Security query property accepts, with the value it takes.</summary>
public sealed class QueryOperator
{
	/// <summary>The operator (<c>name</c>), such as <c>eq</c>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The value type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The value format (<c>format</c>).</summary>
	[JsonPropertyName("format")]
	public string? Format { get; init; }

	/// <summary>The pattern the value must match (<c>pattern</c>).</summary>
	[JsonPropertyName("pattern")]
	public string? Pattern { get; init; }
}
