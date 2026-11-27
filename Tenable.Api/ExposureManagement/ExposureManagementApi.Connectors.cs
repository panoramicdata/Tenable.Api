using Tenable.Api.ExposureManagement.Interfaces;

namespace Tenable.Api.ExposureManagement;

public sealed partial class ExposureManagementApi
{
	/// <summary>Connector sync logs.</summary>
	public IExposureConnectors Connectors => field ??= Client.For<IExposureConnectors>();
}
