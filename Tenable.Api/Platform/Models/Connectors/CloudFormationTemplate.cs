using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An AWS CloudFormation template that gives Tenable access to an account.</summary>
/// <remarks>Tenable's definition gives only an example of this response, which these fields follow.</remarks>
public sealed class CloudFormationTemplate
{
	/// <summary>The template (<c>template_content</c>).</summary>
	[JsonPropertyName("template_content")]
	public string? TemplateContent { get; init; }

	/// <summary>The external ID Tenable assumes the role with (<c>tio_external_id</c>).</summary>
	[JsonPropertyName("tio_external_id")]
	public string? TioExternalId { get; init; }

	/// <summary>The region of Tenable's bucket (<c>tio_bucket_region</c>).</summary>
	[JsonPropertyName("tio_bucket_region")]
	public string? TioBucketRegion { get; init; }

	/// <summary>The Tenable site (<c>tio_site</c>).</summary>
	[JsonPropertyName("tio_site")]
	public string? TioSite { get; init; }

	/// <summary>The KMS key ARN (<c>kms_arn</c>).</summary>
	[JsonPropertyName("kms_arn")]
	public string? KmsArn { get; init; }
}
