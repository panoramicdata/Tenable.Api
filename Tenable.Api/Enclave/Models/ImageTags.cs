using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The tags of the Container Security images (<c>GET public/consec/api/v1/images/tags</c>).</summary>
public sealed class ImageTags
{
	/// <summary>The tags (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public IReadOnlyList<string> Tags { get; init; } = [];
}
