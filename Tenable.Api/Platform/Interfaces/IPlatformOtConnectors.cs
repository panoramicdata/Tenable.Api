using Refit;
using Tenable.Api.Platform.Models.Connectors;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>OT connectors, which link Tenable OT Security deployments (<c>sensors</c>).</summary>
public interface IPlatformOtConnectors
{
	/// <summary>
	/// Creates an OT connector (<c>POST sensors</c>). Requires the Basic [16] role and a linking key from
	/// <see cref="CreateLinkingKeyAsync"/>.
	/// </summary>
	/// <param name="linkingKey">The linking key, sent as the <c>x-linking-key</c> header. It is a secret.</param>
	/// <param name="targetSite">The target site, sent as the <c>x-target-site</c> header.</param>
	/// <param name="request">The connector.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The connector, with its token.</returns>
	[Post("sensors")]
	Task<OtConnector> CreateAsync([Header("x-linking-key")] string linkingKey, [Header("x-target-site")] string targetSite, [Body] OtConnectorCreateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Lists OT connectors (<c>GET sensors/{type}</c>). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.VM_SCANNER.READ</c> privilege.
	/// </summary>
	/// <param name="type">The connector type, <see cref="SensorType.Ot"/>.</param>
	/// <param name="options">Sort and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of connectors.</returns>
	[Get("sensors/{type}")]
	Task<OtConnectorList> ListAsync(SensorType type, [Query] OtConnectorListOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Gets an OT connector (<c>GET sensors/{type}/{id}</c>). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.VM_SCANNER.READ</c> privilege.
	/// </summary>
	/// <param name="type">The connector type, <see cref="SensorType.Ot"/>.</param>
	/// <param name="id">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The connector.</returns>
	[Get("sensors/{type}/{id}")]
	Task<OtConnector> GetAsync(SensorType type, Guid id, CancellationToken cancellationToken);

	/// <summary>
	/// Changes an OT connector (<c>PUT sensors/{type}/{id}</c>). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.VM_SCANNER.EDIT</c> privilege.
	/// </summary>
	/// <param name="type">The connector type, <see cref="SensorType.Ot"/>.</param>
	/// <param name="id">The connector ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the connector is saved.</returns>
	[Put("sensors/{type}/{id}")]
	Task UpdateAsync(SensorType type, Guid id, [Body] OtConnectorUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes an OT connector (<c>DELETE sensors/{type}/{id}</c>). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.VM_SCANNER.DELETE</c> privilege.
	/// </summary>
	/// <param name="type">The connector type, <see cref="SensorType.Ot"/>.</param>
	/// <param name="id">The connector ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the connector is deleted.</returns>
	[Delete("sensors/{type}/{id}")]
	Task DeleteAsync(SensorType type, Guid id, CancellationToken cancellationToken);

	/// <summary>
	/// Generates a linking key for creating an OT connector (<c>POST sensors/{type}/linking-key</c>). Requires the
	/// Administrator [64] role.
	/// </summary>
	/// <param name="type">The connector type, <see cref="SensorType.Ot"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The linking key and target site.</returns>
	[Post("sensors/{type}/linking-key")]
	Task<OtLinkingKey> CreateLinkingKeyAsync(SensorType type, CancellationToken cancellationToken);
}
