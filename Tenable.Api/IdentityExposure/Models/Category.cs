using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A category that groups checkers.</summary>
public sealed class Category
{
	/// <summary>The ID of the category (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the category (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
