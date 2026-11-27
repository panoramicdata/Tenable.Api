using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An AWS key pair.</summary>
public sealed class AwsCredentials
{
	/// <summary>The access key (<c>access_key</c>).</summary>
	[JsonPropertyName("access_key")]
	public string? AccessKey { get; init; }

	/// <summary>The secret key (<c>secret_key</c>). It is a secret.</summary>
	[JsonPropertyName("secret_key")]
	public string? SecretKey { get; init; }
}
