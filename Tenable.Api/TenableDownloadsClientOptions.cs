namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableDownloadsClient"/>, the Tenable Downloads API
/// (<c>https://www.tenable.com/downloads/api/v2</c>).
/// </summary>
/// <remarks>
/// Authenticate with a Downloads API bearer token (from the Tenable Downloads site), sent as
/// <c>Authorization: Bearer &lt;token&gt;</c>.
/// </remarks>
public sealed class TenableDownloadsClientOptions : TenableClientOptions
{
	/// <summary>The base URL of the Tenable Downloads API.</summary>
	public static string DefaultDownloadsBaseUrl { get; } = "https://www.tenable.com/downloads/api/v2/";

	/// <summary>The Downloads API bearer token.</summary>
	public string? BearerToken { get; set; }

	/// <inheritdoc />
	private protected override string DefaultBaseUrl => DefaultDownloadsBaseUrl;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders() => [new("Authorization", "Bearer " + BearerToken)];

	/// <summary>The Downloads API has no POSTs.</summary>
	internal override bool IsReadOnlyPost(string relativePath) => false;

	/// <summary>The Downloads API's GETs only read.</summary>
	internal override bool IsSideEffectGet(string relativePath) => false;

	private protected override void ValidateCredentials() => Require(BearerToken, nameof(BearerToken));
}
