using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The AWS account and regions whose CloudTrails to list (<c>POST settings/connectors/aws/cloudtrails</c>).</summary>
public sealed class CloudTrailListRequest
{
	/// <summary>The regions (<c>region</c>).</summary>
	[JsonPropertyName("region")]
	public required IReadOnlyList<AwsRegion> Region { get; init; }

	/// <summary>The AWS keys to read the trails with (<c>credentials</c>), for a keyed account.</summary>
	[JsonPropertyName("credentials")]
	public AwsCredentials? Credentials { get; init; }

	/// <summary>The AWS account ID (<c>account_id</c>), for a keyless account.</summary>
	[JsonPropertyName("account_id")]
	public string? AccountId { get; init; }
}
