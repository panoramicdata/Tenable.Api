using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One value of an ASM dashboard column and how many assets have it.</summary>
public sealed class DashboardBucket
{
	/// <summary>The value (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>How many assets have it (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public long? Count { get; init; }
}
