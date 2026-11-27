using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>Dashboard widgets, account filters, licence usage and partner details.</summary>
	public IMsspPortal Portal => field ??= Client.For<IMsspPortal>();
}
