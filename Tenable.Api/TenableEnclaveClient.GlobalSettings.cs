using Tenable.Api.Enclave.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableEnclaveClient
{
	/// <summary>Container Security settings that apply to every asset, such as the asset age-out.</summary>
	public IEnclaveGlobalSettings GlobalSettings => field ??= For<IEnclaveGlobalSettings>();
}
