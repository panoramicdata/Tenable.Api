using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates an AWS key from an access key pair (<c>POST business/aws-keys</c>).</summary>
public sealed class AwsKeyCreateRequest : CloudKeyRequest
{
	/// <summary>The AWS access key (<c>access_key</c>).</summary>
	[JsonPropertyName("access_key")]
	public required string AccessKey { get; init; }

	/// <summary>The AWS secret key (<c>secret_key</c>).</summary>
	[JsonPropertyName("secret_key")]
	public required string SecretKey { get; init; }
}
