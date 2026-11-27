using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An AWS account a keyless connector assumes a role in.</summary>
public sealed class ConnectorSubAccount
{
	/// <summary>The AWS account ID (<c>account_id</c>).</summary>
	[JsonPropertyName("account_id")]
	public string? AccountId { get; init; }

	/// <summary>The role to assume (<c>role_arn</c>).</summary>
	[JsonPropertyName("role_arn")]
	public string? RoleArn { get; init; }

	/// <summary>The external ID the role requires (<c>external_id</c>).</summary>
	[JsonPropertyName("external_id")]
	public string? ExternalId { get; init; }

	/// <summary>The account's CloudTrails (<c>trails</c>).</summary>
	[JsonPropertyName("trails")]
	public IReadOnlyList<CloudTrail>? Trails { get; init; }

	/// <summary>Whether imports from the account only read changes (<c>incremental_mode</c>).</summary>
	[JsonPropertyName("incremental_mode")]
	public bool? IncrementalMode { get; init; }
}
