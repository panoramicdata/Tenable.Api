using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The connector and AWS account a CloudFormation template is for (<c>POST settings/connectors/cloudformation-template</c>).</summary>
public sealed class CloudFormationTemplateRequest
{
	/// <summary>The connector ID (<c>connector_id</c>).</summary>
	[JsonPropertyName("connector_id")]
	public required Guid ConnectorId { get; init; }

	/// <summary>The AWS account ID (<c>account_id</c>).</summary>
	[JsonPropertyName("account_id")]
	public required string AccountId { get; init; }
}
