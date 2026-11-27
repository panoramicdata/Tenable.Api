using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The instance and user details that Identity Exposure sends to Tenable Cloud with usage statistics.</summary>
public sealed class CloudStatistics
{
	/// <summary>The unique identifier (UUID) of the Tenable Cloud container that the instance is linked to (<c>containerUuid</c>).</summary>
	[JsonPropertyName("containerUuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The name of the customer (<c>customerName</c>).</summary>
	[JsonPropertyName("customerName")]
	public string? CustomerName { get; init; }

	/// <summary>The type of environment, for example <c>INTERNAL</c> (<c>environmentType</c>).</summary>
	[JsonPropertyName("environmentType")]
	public string? EnvironmentType { get; init; }

	/// <summary>Whether sending usage statistics to Tenable Cloud is enabled (<c>isEnabled</c>).</summary>
	[JsonPropertyName("isEnabled")]
	public bool? IsEnabled { get; init; }

	/// <summary>The unique identifier (UUID) of the current user in Tenable Cloud (<c>userUuid</c>).</summary>
	[JsonPropertyName("userUuid")]
	public string? UserUuid { get; init; }

	/// <summary>The site ID of the instance in Tenable Cloud (<c>siteId</c>).</summary>
	[JsonPropertyName("siteId")]
	public string? SiteId { get; init; }

	/// <summary>The role of the current user, for the usage statistics (<c>role</c>).</summary>
	[JsonPropertyName("role")]
	public string? Role { get; init; }
}
