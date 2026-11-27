using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An AD object that a checker flags as deviant, with the reasons.</summary>
public sealed class DeviantAdObject : AdObject
{
	/// <summary>The IDs of the reasons for which the specified checker flags the AD object (<c>reasons</c>).</summary>
	[JsonPropertyName("reasons")]
	public IReadOnlyList<int> Reasons { get; init; } = [];
}
