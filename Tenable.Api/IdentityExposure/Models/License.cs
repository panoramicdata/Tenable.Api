using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The installed license.</summary>
public sealed class License
{
	/// <summary>The name of the customer that the license belongs to (<c>customerName</c>).</summary>
	[JsonPropertyName("customerName")]
	public string? CustomerName { get; init; }

	/// <summary>The maximum number of active users that the license covers (<c>maxActiveUserCount</c>).</summary>
	[JsonPropertyName("maxActiveUserCount")]
	public int? MaxActiveUserCount { get; init; }

	/// <summary>The current number of active users, or <see langword="null"/> (<c>currentActiveUserCount</c>).</summary>
	[JsonPropertyName("currentActiveUserCount")]
	public int? CurrentActiveUserCount { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the license expires (<c>expirationDateUTC</c>).</summary>
	[JsonPropertyName("expirationDateUTC")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>Whether the end-user license agreement (EULA) is accepted in the interface (<c>inAppEula</c>).</summary>
	[JsonPropertyName("inAppEula")]
	public bool? InAppEula { get; init; }

	/// <summary>The type of license (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The features that the license enables, such as <c>ioe</c> for Indicators of Exposure and <c>ioa</c> for Indicators of Attack (<c>features</c>).</summary>
	[JsonPropertyName("features")]
	public IReadOnlyList<string> Features { get; init; } = [];

	/// <summary>The unique identifier (UUID) of the Tenable Cloud container that the license is linked to, or <see langword="null"/> (<c>containerUuid</c>).</summary>
	[JsonPropertyName("containerUuid")]
	public Guid? ContainerUuid { get; init; }

	/// <summary>The activation code of the license, or <see langword="null"/> (<c>activationCode</c>).</summary>
	[JsonPropertyName("activationCode")]
	public string? ActivationCode { get; init; }

	/// <summary>The product association of the license, or <see langword="null"/> (<c>productAssociation</c>).</summary>
	[JsonPropertyName("productAssociation")]
	public string? ProductAssociation { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the active user count first reached the license limit, or <see langword="null"/> if it has not (<c>maxUsersReachedStartingDate</c>).</summary>
	[JsonPropertyName("maxUsersReachedStartingDate")]
	public DateTimeOffset? MaxUsersReachedStartingDate { get; init; }

	/// <summary>The grace period of the license (<c>gracePeriod</c>).</summary>
	[JsonPropertyName("gracePeriod")]
	public int? GracePeriod { get; init; }
}
