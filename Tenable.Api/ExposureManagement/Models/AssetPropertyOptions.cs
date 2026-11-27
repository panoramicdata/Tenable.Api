using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>GET api/v1/t1/inventory/assets/properties</c>.</summary>
public sealed class AssetPropertyOptions
{
	/// <summary>Only the properties of these asset classes, such as <c>DEVICE</c>, sent as one <c>asset_classes</c> parameter each (<c>asset_classes</c>).</summary>
	[AliasAs("asset_classes")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<string>? AssetClasses { get; init; }
}
