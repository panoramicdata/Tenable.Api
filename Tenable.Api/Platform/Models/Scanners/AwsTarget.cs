using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>An AWS instance an AWS scanner can scan.</summary>
public sealed class AwsTarget
{
	/// <summary>The scanner ID (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public int? ScannerId { get; init; }

	/// <summary>The AWS instance ID (<c>instance_id</c>).</summary>
	[JsonPropertyName("instance_id")]
	public string? InstanceId { get; init; }

	/// <summary>The instance's private IP address (<c>private_ip</c>).</summary>
	[JsonPropertyName("private_ip")]
	public string? PrivateIp { get; init; }

	/// <summary>The instance's public IP address (<c>public_ip</c>).</summary>
	[JsonPropertyName("public_ip")]
	public string? PublicIp { get; init; }

	/// <summary>The instance state (<c>state</c>): <c>running</c>, <c>stopped</c> or <c>terminated</c>.</summary>
	[JsonPropertyName("state")]
	public string? State { get; init; }

	/// <summary>The availability zone (<c>zone</c>), such as <c>us-east-1a</c>.</summary>
	[JsonPropertyName("zone")]
	public string? Zone { get; init; }

	/// <summary>The instance size (<c>type</c>), such as <c>t2.small</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The instance name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
