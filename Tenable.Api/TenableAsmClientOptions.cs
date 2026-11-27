using System.Text.RegularExpressions;

namespace Tenable.Api;

/// <summary>
/// Configuration for <see cref="TenableAsmClient"/>, the Tenable Attack Surface Management API
/// (<c>https://asm.cloud.tenable.com/api/1.0</c>).
/// </summary>
/// <remarks>
/// Authenticate with an ASM API key (Settings, API Key in the ASM console), sent as the bare value of the
/// <c>Authorization</c> header. It never travels in the URL.
/// </remarks>
public sealed partial class TenableAsmClientOptions : TenableClientOptions
{
	/// <summary>The base URL of the Tenable ASM API.</summary>
	public static string DefaultAsmBaseUrl { get; } = "https://asm.cloud.tenable.com/api/1.0/";

	/// <summary>The ASM API key.</summary>
	public string? ApiKey { get; set; }

	/// <inheritdoc />
	private protected override string DefaultBaseUrl => DefaultAsmBaseUrl;

	internal override IReadOnlyList<KeyValuePair<string, string>> AuthenticationHeaders() => [new("Authorization", ApiKey!)];

	/// <summary>
	/// The ASM POSTs that only read: asset and archived-asset lists, inventory queries, the dashboard, searches, counts,
	/// logs, reading a source, and exports (which build a file from the current data and change nothing).
	/// </summary>
	internal override bool IsReadOnlyPost(string relativePath) => ReadOnlyPosts().IsMatch(relativePath);

	/// <summary>The ASM GETs that change something, which a read-only client refuses.</summary>
	internal override bool IsSideEffectGet(string relativePath) => SideEffectGets().IsMatch(relativePath);

	private protected override void ValidateCredentials() => Require(ApiKey, nameof(ApiKey));

	// One alternative per GET that changes something (sends a message, regenerates a key...); placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex SideEffectGets();

	[GeneratedRegex(@"^(assets|assets/export/(csv|json|xlsx)|dashboard|export/download|hiddenassets|inventory|source/[0-9]+|sources/export/(csv|xlsx)|suggestions/(count|list)|tags/search|txt-records/search|user-action-logs)$", RegexOptions.CultureInvariant)]
	private static partial Regex ReadOnlyPosts();
}
