using Tenable.Api.ExposureManagement;
using Tenable.Api.Mssp;
using Tenable.Api.PciAsv;
using Tenable.Api.Platform;
using Tenable.Api.VulnerabilityManagement;
using Tenable.Api.WebAppScanning;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableCloudClient"/>, the Tenable One cloud APIs at <c>https://cloud.tenable.com</c>
/// (Vulnerability Management, Platform and Settings, Web App Scanning, MSSP, Exposure Management and PCI ASV).
/// </summary>
/// <remarks>
/// Authenticate with an API key pair (Settings, My Account, API Keys), sent as
/// <c>X-ApiKeys: accessKey=&lt;access key&gt;;secretKey=&lt;secret key&gt;</c>. Set <see cref="TenableClientOptions.BaseUrl"/>
/// for another region or FedRAMP (<c>https://fedcloud.tenable.com</c>).
/// </remarks>
public sealed class TenableCloudClientOptions : TenableClientOptions
{
	/// <summary>The base URL of the Tenable cloud.</summary>
	public static string DefaultCloudBaseUrl { get; } = "https://cloud.tenable.com/";

	/// <summary>The access key of the API key pair.</summary>
	public string? AccessKey { get; set; }

	/// <summary>The secret key of the API key pair.</summary>
	public string? SecretKey { get; set; }

	/// <inheritdoc />
	private protected override string DefaultBaseUrl => DefaultCloudBaseUrl;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders()
		=> [new("X-ApiKeys", $"accessKey={AccessKey};secretKey={SecretKey}")];

	// Every product's list, asked in turn (an array rather than ||, so every list is reached by any path no list holds).
	private static readonly Func<string, bool>[] ReadOnlyPostLists =
	[
		VulnerabilityManagementReadOnlyPosts.IsMatch,
		PlatformReadOnlyPosts.IsMatch,
		WebAppScanningReadOnlyPosts.IsMatch,
		MsspReadOnlyPosts.IsMatch,
		ExposureManagementReadOnlyPosts.IsMatch,
		PciAsvReadOnlyPosts.IsMatch
	];

	internal override bool IsReadOnlyPost(string relativePath) => Array.Exists(ReadOnlyPostLists, isMatch => isMatch(relativePath));

	// Every product's GETs that change something, asked in turn as the read-only POSTs are.
	private static readonly Func<string, bool>[] SideEffectGetLists =
	[
		VulnerabilityManagementReadOnlyPosts.IsSideEffectGet,
		PlatformReadOnlyPosts.IsSideEffectGet,
		WebAppScanningReadOnlyPosts.IsSideEffectGet,
		MsspReadOnlyPosts.IsSideEffectGet,
		ExposureManagementReadOnlyPosts.IsSideEffectGet,
		PciAsvReadOnlyPosts.IsSideEffectGet
	];

	internal override bool IsSideEffectGet(string relativePath) => Array.Exists(SideEffectGetLists, isMatch => isMatch(relativePath));

	private protected override void ValidateCredentials()
	{
		Require(AccessKey, nameof(AccessKey));
		Require(SecretKey, nameof(SecretKey));
	}
}
