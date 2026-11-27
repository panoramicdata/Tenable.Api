using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A web application asset to add (<c>POST api/v2/was/applications</c>).</summary>
public sealed class WasApplicationRequest
{
	/// <summary>A unique name for the application (<c>user_defined_name</c>).</summary>
	[JsonPropertyName("user_defined_name")]
	public required string UserDefinedName { get; init; }

	/// <summary>The primary URL: protocol, host, port and path (<c>url</c>).</summary>
	[JsonPropertyName("url")]
	public required string Url { get; init; }

	/// <summary>The UUIDs of tags to apply to the application (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public IReadOnlyList<string>? Tags { get; init; }
}
