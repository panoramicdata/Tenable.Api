using Tenable.Api.IdentityExposure;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableIdentityExposureClient"/>, the Tenable Identity Exposure API of one instance.
/// </summary>
/// <remarks>
/// Set <see cref="TenableClientOptionsBase.BaseUrl"/> to the instance, such as <c>https://contoso.tenable.ad</c>, and
/// authenticate with an API key (My Account, API Key), sent as the <c>x-api-key</c> header.
/// </remarks>
public sealed class TenableIdentityExposureClientOptions : TenableClientOptionsBase
{
	/// <summary>The Identity Exposure API key.</summary>
	public string? ApiKey { get; set; }

	/// <inheritdoc />
	private protected override string? DefaultBaseUrl => null;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders() => [new("x-api-key", ApiKey!)];

	internal override bool IsReadOnlyPost(string relativePath) => IdentityExposureReadOnlyPosts.IsMatch(relativePath);

	private protected override void ValidateCredentials() => Require(ApiKey, nameof(ApiKey));
}
