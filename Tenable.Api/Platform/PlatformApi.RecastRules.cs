using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Recast rules, which change the severity of, accept, or change the result of matching findings.</summary>
	public IPlatformRecastRules RecastRules => field ??= Client.For<IPlatformRecastRules>();
}
