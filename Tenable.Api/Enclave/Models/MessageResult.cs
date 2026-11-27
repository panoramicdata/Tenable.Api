using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The confirmation message of an Enclave action.</summary>
public sealed class MessageResult
{
	/// <summary>The message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
