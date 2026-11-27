using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A logo in the MSSP Portal.</summary>
public sealed class Logo
{
	/// <summary>The UUID of the logo (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The UUID of the container holding the logo (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The user-defined name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The file name (<c>filename</c>).</summary>
	[JsonPropertyName("filename")]
	public string? FileName { get; init; }
}
