using Tenable.Api.ReadOnly;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableEnclaveClient"/>, the Tenable Enclave Security APIs (Container Security and the
/// Enclave platform) of one deployment.
/// </summary>
/// <remarks>
/// Set <see cref="TenableClientOptions.BaseUrl"/> to the deployment's full server URL and authenticate with an API
/// key (<see cref="TenableApiKeyClientOptions.ApiKey"/>), sent as the <c>x-apikey</c> header.
/// </remarks>
public sealed class TenableEnclaveClientOptions : TenableApiKeyClientOptions
{
	private protected override string ApiKeyHeader => "x-apikey";

	internal override bool IsReadOnlyPost(string relativePath) => ReadOnlyRouteTable.Enclave.IsReadOnlyPost(relativePath);

	internal override bool IsSideEffectGet(string relativePath) => ReadOnlyRouteTable.Enclave.IsSideEffectGet(relativePath);
}
