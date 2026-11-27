using Tenable.Api.ExposureManagement.Interfaces;

namespace Tenable.Api.ExposureManagement;

public sealed partial class ExposureManagementApi
{
	/// <summary>The inventory of assets, findings and software.</summary>
	public IExposureInventory Inventory => field ??= Client.For<IExposureInventory>();

	/// <summary>Exports of inventory assets and findings.</summary>
	public IExposureInventoryExports InventoryExports => field ??= Client.For<IExposureInventoryExports>();
}
