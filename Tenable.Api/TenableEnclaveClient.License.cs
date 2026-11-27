using Tenable.Api.Enclave.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableEnclaveClient
{
	/// <summary>The Enclave Security platform licence.</summary>
	public IEnclaveLicense License => field ??= For<IEnclaveLicense>();
}
