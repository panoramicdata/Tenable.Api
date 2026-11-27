using Refit;
using Tenable.Api.Platform.Models.Server;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The state and properties of the Tenable Vulnerability Management server (<c>server/...</c>).</summary>
public interface IPlatformServer
{
	/// <summary>Gets the server properties: versions, licence and capabilities (<c>GET server/properties</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The server properties.</returns>
	/// <remarks>Requires the Basic [16] user role.</remarks>
	[Get("server/properties")]
	Task<ServerProperties> GetPropertiesAsync(CancellationToken cancellationToken);

	/// <summary>Gets the server status, such as <c>ready</c> (<c>GET server/status</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The server status.</returns>
	/// <remarks>Requires the Basic [16] user role.</remarks>
	[Get("server/status")]
	Task<ServerStatus> GetStatusAsync(CancellationToken cancellationToken);
}
