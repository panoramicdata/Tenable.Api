using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Cloud connectors, which import assets from AWS, Azure and GCP accounts.</summary>
	public IPlatformCloudConnectors CloudConnectors => field ??= Client.For<IPlatformCloudConnectors>();

	/// <summary>OT connectors, which link Tenable OT Security deployments.</summary>
	public IPlatformOtConnectors OtConnectors => field ??= Client.For<IPlatformOtConnectors>();

	/// <summary>Sensor profiles, which set the software and settings of agents and scanners.</summary>
	public IPlatformSensorProfiles SensorProfiles => field ??= Client.For<IPlatformSensorProfiles>();
}
