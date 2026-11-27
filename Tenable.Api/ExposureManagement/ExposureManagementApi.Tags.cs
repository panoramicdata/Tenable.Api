using Tenable.Api.ExposureManagement.Interfaces;

namespace Tenable.Api.ExposureManagement;

public sealed partial class ExposureManagementApi
{
	/// <summary>Tags and their properties.</summary>
	public IExposureTags Tags => field ??= Client.For<IExposureTags>();
}
