using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>Child containers and their API keys.</summary>
	public IMsspChildContainers ChildContainers => field ??= Client.For<IMsspChildContainers>();
}
