using System.Text.Json;
using Refit;
using Tenable.Api.Platform.Models.Connectors;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Cloud connectors, which import assets from AWS, Azure and GCP accounts (<c>settings/connectors</c>). Each operation
/// requires the Administrator [64] role.
/// </summary>
public interface IPlatformCloudConnectors
{
	/// <summary>Lists cloud connectors (<c>GET settings/connectors</c>).</summary>
	/// <param name="options">Sort and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of connectors.</returns>
	[Get("settings/connectors")]
	Task<ConnectorList> ListAsync([Query] PlatformListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a cloud connector (<c>POST settings/connectors</c>).</summary>
	/// <param name="request">The connector, with its account credentials.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created connector.</returns>
	[Post("settings/connectors")]
	Task<ConnectorResult> CreateAsync([Body] ConnectorRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a cloud connector (<c>GET settings/connectors/{connector_id}</c>).</summary>
	/// <param name="connectorId">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The connector.</returns>
	[Get("settings/connectors/{connectorId}")]
	Task<ConnectorResult> GetAsync(string connectorId, CancellationToken cancellationToken);

	/// <summary>Changes a cloud connector (<c>PUT settings/connectors/{connector_id}</c>).</summary>
	/// <param name="connectorId">The connector ID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The connector's ID.</returns>
	[Put("settings/connectors/{connectorId}")]
	Task<ConnectorId> UpdateAsync(string connectorId, [Body] ConnectorRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a cloud connector (<c>DELETE settings/connectors/{connector_id}</c>).</summary>
	/// <param name="connectorId">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the connector is deleted.</returns>
	[Delete("settings/connectors/{connectorId}")]
	Task DeleteAsync(string connectorId, CancellationToken cancellationToken);

	/// <summary>Starts an import from a cloud connector now (<c>POST settings/connectors/{connector_id}/import</c>).</summary>
	/// <param name="connectorId">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The connector, with its import status.</returns>
	[Post("settings/connectors/{connectorId}/import")]
	Task<ConnectorResult> ImportAsync(string connectorId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the CloudTrails of an AWS account (<c>POST settings/connectors/aws/cloudtrails</c>, read-only). Changes nothing in
	/// Tenable.
	/// </summary>
	/// <param name="request">The account, regions and keys.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The trails.</returns>
	[Post("settings/connectors/aws/cloudtrails")]
	Task<CloudTrailList> ListCloudTrailsAsync([Body] CloudTrailListRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads the Azure Resource Manager template of an Azure Frictionless Assessment connector
	/// (<c>GET settings/connectors/azure-fa/{connector_id}/arm-template</c>).
	/// </summary>
	/// <remarks>
	/// Caution: Tenable does not document whether building the template issues or rotates the storage and automation keys it
	/// contains; a read-only client still sends it, since it reads what the caller can already reach.
	/// </remarks>
	/// <param name="connectorId">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The template, a JSON document to deploy to Azure. It holds storage keys: treat it as a secret.</returns>
	[Get("settings/connectors/azure-fa/{connectorId}/arm-template")]
	Task<JsonElement> GetArmTemplateAsync(string connectorId, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads the AWS CloudFormation template of an AWS Frictionless Assessment connector
	/// (<c>POST settings/connectors/cloudformation-template</c>).
	/// </summary>
	/// <remarks>
	/// A read-only client refuses it: Tenable does not document whether building the template issues the external ID it
	/// returns, so it is not treated as a pure read.
	/// </remarks>
	/// <param name="request">The connector and AWS account.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The template.</returns>
	[Post("settings/connectors/cloudformation-template")]
	Task<CloudFormationTemplate> GetCloudFormationTemplateAsync([Body] CloudFormationTemplateRequest request, CancellationToken cancellationToken);
}
