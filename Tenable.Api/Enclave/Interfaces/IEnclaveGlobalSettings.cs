using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Container Security settings that apply to every asset (<c>public/consec/api/v1/global-settings</c>).</summary>
public interface IEnclaveGlobalSettings
{
	/// <summary>
	/// Gets the asset age-out settings (<c>GET public/consec/api/v1/global-settings/asset-age-out</c>). Requires the
	/// <c>permConSecScheduleScan</c> permission.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings.</returns>
	[Get("public/consec/api/v1/global-settings/asset-age-out")]
	Task<AssetAgeOutSettings> GetAssetAgeOutAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Changes the asset age-out settings (<c>PATCH public/consec/api/v1/global-settings/asset-age-out</c>). Requires the
	/// <c>permConSecScheduleScan</c> permission.
	/// </summary>
	/// <param name="request">The settings to change.</param>
	/// <param name="run">
	/// <see langword="true"/> to run the age-out (deleting old assets) as soon as the settings are saved; <see langword="null"/>
	/// to leave it to the schedule.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings as saved.</returns>
	[Patch("public/consec/api/v1/global-settings/asset-age-out")]
	Task<AssetAgeOutSettings> UpdateAssetAgeOutAsync([Body] AssetAgeOutUpdateRequest request, [AliasAs("run")] bool? run, CancellationToken cancellationToken);
}
