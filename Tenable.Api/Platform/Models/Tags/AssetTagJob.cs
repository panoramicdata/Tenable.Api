using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The background job that adds or removes asset tags.</summary>
public sealed class AssetTagJob
{
	/// <summary>The job UUID (<c>job_uuid</c>).</summary>
	[JsonPropertyName("job_uuid")]
	public string? JobUuid { get; init; }
}
