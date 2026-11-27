using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An attack type, one of the Indicators of Attack (IoAs) that Identity Exposure evaluates.</summary>
public sealed class AttackType
{
	/// <summary>The ID of the attack type (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The code name of the attack type, for example <c>I-DCSync</c> (<c>codeName</c>).</summary>
	[JsonPropertyName("codeName")]
	public string? CodeName { get; init; }

	/// <summary>The localized name of the attack type (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The YARA rules that describe the attacks that the attack type detects (<c>yaraRules</c>).</summary>
	[JsonPropertyName("yaraRules")]
	public string? YaraRules { get; init; }

	/// <summary>The localized description of the attack type (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The description of the attack type in the MITRE ATT&amp;CK framework, in Markdown (<c>mitreAttackDescription</c>).</summary>
	[JsonPropertyName("mitreAttackDescription")]
	public string? MitreAttackDescription { get; init; }

	/// <summary>Deprecated. The default severity of the attacks that the attack type detects. Use the <c>O-CRITICITY</c> attack type option instead (<c>criticity</c>).</summary>
	[JsonPropertyName("criticity")]
	public string? Criticity { get; init; }

	/// <summary>The resources that explain the attacks that the attack type detects (<c>resources</c>).</summary>
	[JsonPropertyName("resources")]
	public IReadOnlyList<ResourceLink> Resources { get; init; } = [];

	/// <summary>The localized description template of the attack vector, with a placeholder in the form <c>&lt;%= name %></c> for each attribute (<c>vectorTemplate</c>).</summary>
	[JsonPropertyName("vectorTemplate")]
	public string? VectorTemplate { get; init; }

	/// <summary>The placeholders in the attack vector template (<c>vectorTemplateReplacements</c>).</summary>
	[JsonPropertyName("vectorTemplateReplacements")]
	public IReadOnlyList<TemplateReplacement> VectorTemplateReplacements { get; init; } = [];

	/// <summary>The relative performance cost of detecting the attack type, such as <c>heavy</c>, <c>normal</c> or <c>low</c> (<c>eventWeight</c>).</summary>
	[JsonPropertyName("eventWeight")]
	public string? EventWeight { get; init; }
}
