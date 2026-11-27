using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>Web App Scanning plugins (<c>was/v2/plugins/...</c>).</summary>
public interface IWasPlugins
{
	/// <summary>Lists the plugins Web App Scanning scans use (<c>GET was/v2/plugins</c>).</summary>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of plugins.</returns>
	[Get("was/v2/plugins")]
	Task<WasPage<WasPluginSummary>> ListAsync([Query] WasPageOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets the details of a plugin (<c>GET was/v2/plugins/{plugin_id}</c>).</summary>
	/// <param name="pluginId">The plugin ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The plugin.</returns>
	[Get("was/v2/plugins/{pluginId}")]
	Task<WasPlugin> GetAsync(int pluginId, CancellationToken cancellationToken);
}
