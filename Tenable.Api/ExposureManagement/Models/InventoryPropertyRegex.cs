using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A pattern the values of an inventory property match.</summary>
public sealed class InventoryPropertyRegex
{
	/// <summary>An example value (<c>hint</c>).</summary>
	[JsonPropertyName("hint")]
	public string? Hint { get; init; }

	/// <summary>The regular expression (<c>expression</c>).</summary>
	[JsonPropertyName("expression")]
	public string? Expression { get; init; }
}
