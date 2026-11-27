using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A dashboard of the current user.</summary>
public sealed class Dashboard
{
	/// <summary>The ID of the dashboard (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the dashboard (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The position of the dashboard in the display order (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public int? Order { get; init; }

	/// <summary>The ID of the user who created the dashboard (<c>userId</c>).</summary>
	[JsonPropertyName("userId")]
	public int? UserId { get; init; }
}
