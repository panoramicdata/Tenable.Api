using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>The fields, operators and values each search can filter on.</summary>
	public IWasFilters Filters => field ??= Client.For<IWasFilters>();
}
