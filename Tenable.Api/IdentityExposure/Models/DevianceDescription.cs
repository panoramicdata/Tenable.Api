using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The description of a deviance: a template and the placeholders the deviance attributes fill.</summary>
public sealed class DevianceDescription
{
	/// <summary>The localized description template, with a placeholder in the form <c>&lt;%= name %></c> for each incriminating attribute value (<c>template</c>).</summary>
	[JsonPropertyName("template")]
	public string? Template { get; init; }

	/// <summary>The placeholders in the description template (<c>replacements</c>).</summary>
	[JsonPropertyName("replacements")]
	public IReadOnlyList<TemplateReplacement> Replacements { get; init; } = [];
}
