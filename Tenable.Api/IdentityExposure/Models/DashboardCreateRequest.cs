using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A dashboard to create (<c>POST api/dashboards</c>).</summary>
public sealed class DashboardCreateRequest
{
	/// <summary>The name of the dashboard (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The position of the dashboard in the display order (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public required int Order { get; init; }
}
