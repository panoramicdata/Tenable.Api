using System.Text.Json;
using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Directives;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An instruction created for one agent (<c>POST scanners/null/agents/{agent_id}/directives</c>).</summary>
public sealed class AgentDirectiveResult : DirectiveResultBase
{
	/// <summary>The options sent with the instruction (<c>options</c>), as given.</summary>
	[JsonPropertyName("options")]
	public JsonElement? Options { get; init; }
}
