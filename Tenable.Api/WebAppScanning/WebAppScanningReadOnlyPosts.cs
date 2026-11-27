using System.Text.RegularExpressions;

namespace Tenable.Api.WebAppScanning;

/// <summary>The Web App Scanning POSTs that only read, which a read-only client may send.</summary>
internal static partial class WebAppScanningReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Pattern().IsMatch(relativePath);

	// One alternative per read-only POST path; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex Pattern();
}
