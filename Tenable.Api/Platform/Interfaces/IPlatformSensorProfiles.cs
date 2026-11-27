using Refit;
using Tenable.Api.Platform.Models.SensorProfiles;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Sensor profiles, which set the software version, plugin set and settings of the agents or scanners assigned to them
/// (<c>sensors/profiles</c>). Use <see cref="IPlatformScannerProfiles"/> to assign scanners to a profile.
/// </summary>
public interface IPlatformSensorProfiles
{
	/// <summary>
	/// Lists the profiles of a sensor type (<c>GET sensors/profiles/{sensor_type}</c>). Requires the Scan Operator [24] role
	/// or the matching <c>VM.VM_SENSOR.*.READ</c> privilege.
	/// </summary>
	/// <param name="sensorType">Agent or scanner profiles.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The profiles.</returns>
	[Get("sensors/profiles/{sensorType}")]
	Task<SensorProfileList> ListAsync(SensorProfileType sensorType, CancellationToken cancellationToken);

	/// <summary>Creates a profile (<c>POST sensors/profiles/{sensor_type}</c>). Requires the Scan Manager [40] role.</summary>
	/// <param name="sensorType">Agent or scanner profile.</param>
	/// <param name="request">The profile.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new profile's UUID.</returns>
	[Post("sensors/profiles/{sensorType}")]
	Task<SensorProfileId> CreateAsync(SensorProfileType sensorType, [Body] SensorProfileRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Gets a profile (<c>GET sensors/profiles/{sensor_type}/{profile_uuid}</c>). Requires the Scan Operator [24] role or the
	/// matching <c>VM.VM_SENSOR.*.READ</c> privilege.
	/// </summary>
	/// <param name="sensorType">Agent or scanner profile.</param>
	/// <param name="profileUuid">The profile UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The profile.</returns>
	[Get("sensors/profiles/{sensorType}/{profileUuid}")]
	Task<SensorProfile> GetAsync(SensorProfileType sensorType, Guid profileUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Replaces a profile's name, description and configuration (<c>PUT sensors/profiles/{sensor_type}/{profile_uuid}</c>).
	/// Requires the Scan Manager [40] role or the matching <c>EDIT</c> privilege.
	/// </summary>
	/// <param name="sensorType">Agent or scanner profile.</param>
	/// <param name="profileUuid">The profile UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the profile is saved.</returns>
	[Put("sensors/profiles/{sensorType}/{profileUuid}")]
	Task UpdateAsync(SensorProfileType sensorType, Guid profileUuid, [Body] SensorProfileRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a profile and moves its sensors to the default profile, in the background
	/// (<c>DELETE sensors/profiles/{sensor_type}/{profile_uuid}</c>). Requires the Scan Manager [40] role or the matching
	/// <c>DELETE</c> privilege.
	/// </summary>
	/// <param name="sensorType">Agent or scanner profile.</param>
	/// <param name="profileUuid">The profile UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The background task.</returns>
	[Delete("sensors/profiles/{sensorType}/{profileUuid}")]
	Task<SensorProfileDeleteResult> DeleteAsync(SensorProfileType sensorType, Guid profileUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Copies a profile (<c>POST sensors/profiles/{sensor_type}/{profile_uuid}/clone</c>). Requires the Scan Manager [40] role.
	/// </summary>
	/// <param name="sensorType">Agent or scanner profile.</param>
	/// <param name="profileUuid">The UUID of the profile to copy.</param>
	/// <param name="request">The copy's name and description.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The copy's UUID.</returns>
	[Post("sensors/profiles/{sensorType}/{profileUuid}/clone")]
	Task<SensorProfileId> CloneAsync(SensorProfileType sensorType, Guid profileUuid, [Body] SensorProfileCloneRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the plugin sets a profile can pin, newest first (<c>GET sensors/profiles/feed_versions</c>). Requires the Basic
	/// [16] role or the <c>VM.VM_SENSOR.VM_AGENT.READ</c> privilege.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The plugin set identifiers, such as <c>202512101056</c>.</returns>
	[Get("sensors/profiles/feed_versions")]
	Task<IReadOnlyList<string>> ListFeedVersionsAsync(CancellationToken cancellationToken);
}
