using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>The current user's folders.</summary>
	public IWasFolders Folders => field ??= Client.For<IWasFolders>();
}
