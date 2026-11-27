using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The product the license is associated with.</summary>
public sealed class LicenseProductAssociation
{
	/// <summary>The product association of the license, or <see langword="null"/> (<c>productAssociation</c>).</summary>
	[JsonPropertyName("productAssociation")]
	public string? ProductAssociation { get; init; }
}
