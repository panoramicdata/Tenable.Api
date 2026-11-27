using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The security score of a directory.</summary>
public sealed class Score
{
	/// <summary>The ID of the directory (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The compliance score of the directory, from 0 to 100, or <see langword="null"/> if it has not been calculated (<c>score</c>).</summary>
	[JsonPropertyName("score")]
	public double? Value { get; init; }
}
