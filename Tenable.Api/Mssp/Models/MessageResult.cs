using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A short message about an operation.</summary>
public sealed class MessageResult
{
	/// <summary>The message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
