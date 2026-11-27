using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>The resource links shown to customer accounts.</summary>
	public IMsspResourceLinks ResourceLinks => field ??= Client.For<IMsspResourceLinks>();
}
