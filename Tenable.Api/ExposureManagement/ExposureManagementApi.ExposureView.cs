using Tenable.Api.ExposureManagement.Interfaces;

namespace Tenable.Api.ExposureManagement;

public sealed partial class ExposureManagementApi
{
	/// <summary>Exposure view cards.</summary>
	public IExposureView ExposureView => field ??= Client.For<IExposureView>();
}
