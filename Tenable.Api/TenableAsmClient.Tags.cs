using Tenable.Api.Asm.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableAsmClient
{
	/// <summary>Tags and custom columns, and tagging assets.</summary>
	public IAsmTags Tags => field ??= For<IAsmTags>();

	/// <summary>Settings that apply to every inventory, such as the asset properties.</summary>
	public IAsmGlobal Global => field ??= For<IAsmGlobal>();

	/// <summary>Subscription alerts.</summary>
	public IAsmAlerts Alerts => field ??= For<IAsmAlerts>();
}
