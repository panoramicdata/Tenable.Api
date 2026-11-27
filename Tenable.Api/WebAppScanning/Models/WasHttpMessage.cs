using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>An HTTP request or response recorded with a vulnerability.</summary>
public sealed class WasHttpMessage
{
	/// <summary>The headers, as text (<c>headers</c>).</summary>
	[JsonPropertyName("headers")]
	public string? Headers { get; init; }

	/// <summary>The body (<c>body</c>).</summary>
	[JsonPropertyName("body")]
	public string? Body { get; init; }

	/// <summary>For a response, how long the target took to respond, in seconds (<c>time</c>).</summary>
	[JsonPropertyName("time")]
	public double? Time { get; init; }
}
