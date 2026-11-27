using Tenable.Api.Asm.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableAsmClient
{
	/// <summary>Assets: reading them, and moving, copying and archiving them in bulk.</summary>
	public IAsmAssets Assets => field ??= For<IAsmAssets>();

	/// <summary>Inventories, and the assets of the current one.</summary>
	public IAsmInventories Inventories => field ??= For<IAsmInventories>();

	/// <summary>Sources: the domains, IP ranges, ASNs, TLDs, keywords and cloud integrations that feed the inventory.</summary>
	public IAsmSources Sources => field ??= For<IAsmSources>();

	/// <summary>Subscriptions (smart folders): saved filters that raise alerts.</summary>
	public IAsmSubscriptions Subscriptions => field ??= For<IAsmSubscriptions>();

	/// <summary>Sources ASM suggests adding to the inventory.</summary>
	public IAsmSuggestions Suggestions => field ??= For<IAsmSuggestions>();

	/// <summary>DNS TXT records found for the sources.</summary>
	public IAsmTxtRecords TxtRecords => field ??= For<IAsmTxtRecords>();

	/// <summary>Aggregate counts of the inventory.</summary>
	public IAsmDashboard Dashboard => field ??= For<IAsmDashboard>();

	/// <summary>Exports of assets and sources, and their downloads.</summary>
	public IAsmExports Exports => field ??= For<IAsmExports>();

	/// <summary>The audit log of user actions.</summary>
	public IAsmLogs Logs => field ??= For<IAsmLogs>();
}
