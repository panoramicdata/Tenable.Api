using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of the inventory searches.</summary>
public sealed class InventorySearchOptions : ExposurePageOptions
{
	/// <summary>Extra properties to include in each result, comma-separated (<c>extra_properties</c>).</summary>
	[AliasAs("extra_properties")]
	public string? ExtraProperties { get; init; }
}
