using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>When each data namespace of an ASM asset was last queued for update (<c>app_updates</c>).</summary>
public sealed class AssetAppUpdates
{
	/// <summary>When the <c>domaininfo</c> data was last queued for update.</summary>
	[JsonPropertyName("domaininfo")]
	public DateTimeOffset? Domaininfo { get; init; }

	/// <summary>When the <c>ipgeo</c> data was last queued for update.</summary>
	[JsonPropertyName("ipgeo")]
	public DateTimeOffset? Ipgeo { get; init; }

	/// <summary>When the <c>own_body</c> data was last queued for update.</summary>
	[JsonPropertyName("own_body")]
	public DateTimeOffset? OwnBody { get; init; }

	/// <summary>When the <c>own_header</c> data was last queued for update.</summary>
	[JsonPropertyName("own_header")]
	public DateTimeOffset? OwnHeader { get; init; }

	/// <summary>When the <c>ports</c> data was last queued for update.</summary>
	[JsonPropertyName("ports")]
	public DateTimeOffset? Ports { get; init; }

	/// <summary>When the <c>rbls</c> data was last queued for update.</summary>
	[JsonPropertyName("rbls")]
	public DateTimeOffset? Rbls { get; init; }

	/// <summary>When the <c>screenshot</c> data was last queued for update.</summary>
	[JsonPropertyName("screenshot")]
	public DateTimeOffset? Screenshot { get; init; }

	/// <summary>When the <c>ssl</c> data was last queued for update.</summary>
	[JsonPropertyName("ssl")]
	public DateTimeOffset? Ssl { get; init; }

	/// <summary>When the <c>wtech</c> data was last queued for update.</summary>
	[JsonPropertyName("wtech")]
	public DateTimeOffset? Wtech { get; init; }
}
