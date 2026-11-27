using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>One value an agent's select setting allows.</summary>
public sealed class AgentSettingValue
{
	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>What the value means, where Tenable explains it (<c>label</c>).</summary>
	[JsonPropertyName("label")]
	public string? Label { get; init; }
}
