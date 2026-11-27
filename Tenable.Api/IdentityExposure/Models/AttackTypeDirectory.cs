using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An attack type enabled on a directory.</summary>
public sealed class AttackTypeDirectory
{
	/// <summary>The ID of the attack type (<c>attackTypeId</c>).</summary>
	[JsonPropertyName("attackTypeId")]
	public required int AttackTypeId { get; init; }

	/// <summary>The ID of the directory (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public required int DirectoryId { get; init; }
}
