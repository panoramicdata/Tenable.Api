using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>Logos, and assigning them to customer accounts.</summary>
	public IMsspLogos Logos => field ??= Client.For<IMsspLogos>();
}
