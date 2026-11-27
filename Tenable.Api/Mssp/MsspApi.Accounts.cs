using Tenable.Api.Mssp.Interfaces;

namespace Tenable.Api.Mssp;

public sealed partial class MsspApi
{
	/// <summary>Child accounts, quotes and evaluation accounts.</summary>
	public IMsspAccounts Accounts => field ??= Client.For<IMsspAccounts>();
}
