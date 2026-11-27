using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Renames or reorders a dashboard (<c>PATCH api/dashboards/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class DashboardUpdateRequest
{
	/// <summary>The name of the dashboard (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The position of the dashboard in the display order (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public int? Order { get; init; }
}
