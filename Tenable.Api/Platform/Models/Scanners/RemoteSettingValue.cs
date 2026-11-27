using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A value a remote setting allows.</summary>
public sealed class RemoteSettingValue
{
	/// <summary>The value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }
}
