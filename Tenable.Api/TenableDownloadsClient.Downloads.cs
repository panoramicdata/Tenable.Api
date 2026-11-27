using Tenable.Api.Downloads.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableDownloadsClient
{
	/// <summary>Product download pages and their files.</summary>
	public IDownloadsPages Pages => field ??= For<IDownloadsPages>();
}
