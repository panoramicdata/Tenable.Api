using Refit;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The container-wide scanner settings (<c>scanners/config</c>).</summary>
public interface IPlatformScannerConfig
{
	/// <summary>Gets the scanner settings (<c>GET scanners/config</c>). Requires the Scan Manager [40] role or the <c>VM.VM_SENSOR.VM_SCANNER.READ</c> privilege.</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings.</returns>
	[Get("scanners/config")]
	Task<ScannerConfiguration> GetAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Changes the scanner settings, such as how many scanners may update at once (<c>PUT scanners/config</c>). Requires the Scan Manager
	/// [40] role.
	/// </summary>
	/// <param name="request">The new settings.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings as saved.</returns>
	[Put("scanners/config")]
	Task<ScannerConfiguration> UpdateAsync([Body] ScannerConfiguration request, CancellationToken cancellationToken);
}
