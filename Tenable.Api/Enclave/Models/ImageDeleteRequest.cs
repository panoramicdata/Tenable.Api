using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The Container Security images to delete (<c>POST public/consec/api/v1/images/delete</c>).</summary>
public sealed class ImageDeleteRequest
{
	/// <summary>The images' asset IDs (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public required IReadOnlyList<Guid> AssetIds { get; init; }
}
