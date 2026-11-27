using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Asset tags: categories, values and their assignment to assets.</summary>
	public IPlatformTags Tags => field ??= Client.For<IPlatformTags>();
}
