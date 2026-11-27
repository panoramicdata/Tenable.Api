using System.Text.RegularExpressions;

namespace Tenable.Api.Platform;

/// <summary>The Platform and Settings POSTs that only read, which a read-only client may send.</summary>
internal static partial class PlatformReadOnlyPosts
{
	/// <summary>Whether a POST to <paramref name="relativePath"/> (no leading or trailing slash) only reads.</summary>
	public static bool IsMatch(string relativePath)
		=> AccessAndAgents().IsMatch(relativePath) || ScannersAndConnectors().IsMatch(relativePath);

	// Access control, agents, credentials, exclusions, permissions and server. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(@"^(?!)$", RegexOptions.CultureInvariant)]
	private static partial Regex AccessAndAgents();

	// Scanners, networks, connectors, profiles, recast rules and tags. One alternative per path; placeholders as [^/]+.
	[GeneratedRegex(
		@"^(?:v1/recast/rules/search|settings/connectors/aws/cloudtrails|settings/connectors/cloudformation-template)$",
		RegexOptions.CultureInvariant)]
	private static partial Regex ScannersAndConnectors();
}
