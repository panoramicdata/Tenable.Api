using System.Text.RegularExpressions;

namespace Tenable.Api.Platform;

/// <summary>The Platform and Settings POSTs that only read, which a read-only client may send, and its GETs that change something, which it refuses.</summary>
internal static partial class PlatformReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath) => Array.Exists(Patterns, pattern => pattern.IsMatch(relativePath));

	// Each agent's list, asked in turn (an array rather than ||, so every list is covered by any non-matching path).
	private static readonly Regex[] Patterns = [AccessAndAgents(), ScannersAndConnectors()];

	// Access control, agents, credentials, exclusions, permissions and server. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex AccessAndAgents();

	// Scanners, networks, connectors, profiles, recast rules and tags. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(
		@"^(?:v1/recast/rules/search|settings/connectors/aws/cloudtrails)$",
		RegexOptions.CultureInvariant)]
	private static partial Regex ScannersAndConnectors();

	/// <summary>
	/// Whether a GET to <paramref name="relativePath"/> (no leading or trailing slash) changes something (sends a message,
	/// replaces a certificate...), so a read-only client refuses it.
	/// </summary>
	public static bool IsSideEffectGet(string relativePath) => SideEffectGets().IsMatch(relativePath);

	// One alternative per GET that changes something; placeholders as [^/]+. Refused to be safe: the ARM template carries storage and automation keys, and Tenable does not say whether building it issues or rotates them.
	[GeneratedRegex(@"^settings/connectors/azure-fa/[^/]+/arm-template$", RegexOptions.CultureInvariant)]
	private static partial Regex SideEffectGets();
}
