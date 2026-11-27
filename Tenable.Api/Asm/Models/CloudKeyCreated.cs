using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A cloud key ASM created.</summary>
public sealed class CloudKeyCreated
{
	/// <summary>The new key ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public long Id { get; init; }

	/// <summary>For an AWS access key, the ARN of its user (<c>aws_user_arn</c>).</summary>
	[JsonPropertyName("aws_user_arn")]
	public string? AwsUserArn { get; init; }

	/// <summary>For a keyless AWS key, the external ID ASM uses when it assumes the role (<c>external_id</c>).</summary>
	[JsonPropertyName("external_id")]
	public string? ExternalId { get; init; }
}
