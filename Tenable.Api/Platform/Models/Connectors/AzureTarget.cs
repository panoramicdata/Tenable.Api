using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>Azure resources an Azure Frictionless Assessment connector assesses: a resource group, a tag, or both.</summary>
public sealed class AzureTarget
{
	/// <summary>The resource group (<c>resource_group</c>).</summary>
	[JsonPropertyName("resource_group")]
	public string? ResourceGroup { get; init; }

	/// <summary>The tag key (<c>tag_key</c>).</summary>
	[JsonPropertyName("tag_key")]
	public string? TagKey { get; init; }

	/// <summary>The tag value (<c>tag_value</c>).</summary>
	[JsonPropertyName("tag_value")]
	public string? TagValue { get; init; }
}
