using Tenable.Api.Enclave;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableEnclaveClient"/>, the Tenable Enclave Security APIs (Container Security and the
/// Enclave platform) of one deployment.
/// </summary>
/// <remarks>
/// Set <see cref="TenableClientOptionsBase.BaseUrl"/> to the deployment's full server URL and authenticate with an API
/// key, sent as the <c>x-apikey</c> header.
/// </remarks>
public sealed class TenableEnclaveClientOptions : TenableClientOptionsBase
{
	/// <summary>The Enclave API key.</summary>
	public string? ApiKey { get; set; }

	/// <inheritdoc />
	private protected override string? DefaultBaseUrl => null;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders() => [new("x-apikey", ApiKey!)];

	internal override bool IsReadOnlyPost(string relativePath) => EnclaveReadOnlyPosts.IsMatch(relativePath);

	private protected override void ValidateCredentials() => Require(ApiKey, nameof(ApiKey));
}
