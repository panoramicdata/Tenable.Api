using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates an AWS key that assumes a role (<c>POST business/aws-keys/keyless</c>).</summary>
public sealed class AwsKeylessKeyCreateRequest : CloudKeyRequest
{
	/// <summary>The ARN of the role ASM assumes to read the AWS assets (<c>role_arn</c>).</summary>
	[JsonPropertyName("role_arn")]
	public required string RoleArn { get; init; }
}
