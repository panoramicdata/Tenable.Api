namespace Tenable.Api;

/// <summary>
/// The options of a client that authenticates with one API key sent in one header, and has no default base URL:
/// <see cref="TenableIdentityExposureClientOptions"/> and <see cref="TenableEnclaveClientOptions"/>.
/// </summary>
public abstract class TenableApiKeyClientOptions : TenableClientOptions
{
	private protected TenableApiKeyClientOptions()
	{
	}

	/// <summary>The API key.</summary>
	public string? ApiKey { get; set; }

	/// <summary>The header the API key is sent in.</summary>
	private protected abstract string ApiKeyHeader { get; }

	/// <inheritdoc />
	private protected override string? DefaultBaseUrl => null;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders() => [new(ApiKeyHeader, ApiKey!)];

	private protected override void ValidateCredentials() => Require(ApiKey, nameof(ApiKey));
}
