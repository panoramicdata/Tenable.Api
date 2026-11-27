using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>Account groups.</summary>
	public IMsspAccountGroups AccountGroups => field ??= Client.For<IMsspAccountGroups>();
}
