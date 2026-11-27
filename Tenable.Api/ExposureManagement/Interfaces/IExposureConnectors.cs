using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>Exposure Management connectors (<c>api/v1/t1/connectors/...</c>).</summary>
public interface IExposureConnectors
{
	/// <summary>
	/// Lists the logs of connector syncs, the attempts to ingest data from third-party systems
	/// (<c>GET api/v1/t1/connectors/logs</c>). In beta: the response may change.
	/// </summary>
	/// <param name="options">Connector, status and date filters; <see langword="null"/> for every log.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The sync logs.</returns>
	[Get("api/v1/t1/connectors/logs")]
	Task<ConnectorLogList> ListLogsAsync([Query] ConnectorLogOptions? options, CancellationToken cancellationToken);
}
