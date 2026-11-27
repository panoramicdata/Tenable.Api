using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>The domains of customer accounts.</summary>
	public IMsspDomains Domains => field ??= Client.For<IMsspDomains>();
}
