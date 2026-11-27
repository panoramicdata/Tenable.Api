using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The AWS account of an AWS Frictionless Assessment connector.</summary>
public sealed class ConnectorAccount
{
	/// <summary>The AWS account ID (<c>account_id</c>).</summary>
	[JsonPropertyName("account_id")]
	public string? AccountId { get; init; }

	/// <summary>The role Tenable assumes (<c>role_arn</c>), returned.</summary>
	[JsonPropertyName("role_arn")]
	public string? RoleArn { get; init; }
}
