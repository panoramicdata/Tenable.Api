using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Tag values to delete (<c>POST tags/values/delete-requests</c>).</summary>
public sealed class TagValueDeleteRequest
{
	/// <summary>The values' UUIDs (<c>values</c>).</summary>
	[JsonPropertyName("values")]
	public required IReadOnlyList<Guid> Values { get; init; }
}
