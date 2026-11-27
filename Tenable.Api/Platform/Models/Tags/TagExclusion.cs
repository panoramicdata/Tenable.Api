using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>An asset a dynamic tag value's filter matches but which is kept untagged.</summary>
public sealed class TagExclusion
{
	/// <summary>The tag value UUID (<c>value_uuid</c>).</summary>
	[JsonPropertyName("value_uuid")]
	public string? ValueUuid { get; init; }

	/// <summary>The container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The asset UUID (<c>asset_uuid</c>).</summary>
	[JsonPropertyName("asset_uuid")]
	public string? AssetUuid { get; init; }

	/// <summary>The asset name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The asset's IPv4 addresses (<c>ipv4</c>).</summary>
	[JsonPropertyName("ipv4")]
	public IReadOnlyList<string> Ipv4 { get; init; } = [];

	/// <summary>The products that found the asset (<c>sources</c>), such as <c>WAS</c>.</summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<string> Sources { get; init; } = [];
}
