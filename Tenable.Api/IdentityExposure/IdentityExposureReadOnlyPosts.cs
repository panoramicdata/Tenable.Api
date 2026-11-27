using System.Text.RegularExpressions;

namespace Tenable.Api.IdentityExposure;

/// <summary>The Identity Exposure POSTs that only read, which a read-only client may send, and its GETs that change something, which it refuses.</summary>
internal static partial class IdentityExposureReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Pattern().IsMatch(relativePath);

	// One alternative per read-only POST path; placeholders as [^/]+. The PATCHes that share the deviance search paths
	// are never consulted here: only a POST reaches this list.
	[GeneratedRegex(
		@"^(?:"
			+ @"api/profiles/[^/]+/checkers/[^/]+/ad-objects/search"
			+ @"|api/profiles/[^/]+/checkers/[^/]+/ad-objects/[^/]+/deviances"
			+ @"|api/profiles/[^/]+/checkers/[^/]+/deviances"
			+ @"|api/profiles/[^/]+/infrastructures/[^/]+/directories/[^/]+/events/[^/]+/deviances"
			+ @"|api/events/search"
			+ @")$",
		RegexOptions.CultureInvariant)]
	private static partial Regex Pattern();

	/// <summary>
	/// Whether a GET to <paramref name="relativePath"/> (no leading or trailing slash) changes something (sends a message,
	/// replaces a certificate...), so a read-only client refuses it.
	/// </summary>
	public static bool IsSideEffectGet(string relativePath) => SideEffectGets().IsMatch(relativePath);

	// One alternative per GET that changes something; placeholders as [^/]+.
	[GeneratedRegex(
		@"^(?:"
			+ @"api/saml-configuration/generate-certificate"
			+ @"|api/syslogs/test-message/[^/]+"
			+ @"|api/email-notifiers/test-message/[^/]+"
			+ @")$",
		RegexOptions.CultureInvariant)]
	private static partial Regex SideEffectGets();
}
