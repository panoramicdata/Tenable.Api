using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds an AWS source (<c>POST source/aws/add</c>).</summary>
public sealed class AwsSourceAddRequest : SourceKeyRequest
{
	/// <summary>The source name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
