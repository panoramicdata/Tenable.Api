using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The outcome of a resource link change.</summary>
public sealed class ResourceLinkMessage
{
	/// <summary>The status code, such as <c>MSSP_1001</c> (<c>code</c>).</summary>
	[JsonPropertyName("code")]
	public string? Code { get; init; }

	/// <summary>The status message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
