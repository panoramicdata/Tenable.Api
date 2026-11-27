using Tenable.Api.ReadOnly;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableIdentityExposureClient"/>, the Tenable Identity Exposure API of one instance.
/// </summary>
/// <remarks>
/// Set <see cref="TenableClientOptions.BaseUrl"/> to the instance, such as <c>https://contoso.tenable.ad</c>, and
/// authenticate with an API key (My Account, API Key; <see cref="TenableApiKeyClientOptions.ApiKey"/>), sent as the
/// <c>x-api-key</c> header.
/// </remarks>
public sealed class TenableIdentityExposureClientOptions : TenableApiKeyClientOptions
{
	private protected override string ApiKeyHeader => "x-api-key";

	internal override bool IsReadOnlyPost(string relativePath) => ReadOnlyRouteTable.IdentityExposure.IsReadOnlyPost(relativePath);

	internal override bool IsSideEffectGet(string relativePath) => ReadOnlyRouteTable.IdentityExposure.IsSideEffectGet(relativePath);
}
