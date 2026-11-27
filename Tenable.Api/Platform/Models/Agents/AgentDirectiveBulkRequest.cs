using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The agents to send an instruction to, and the instruction.</summary>
public sealed class AgentDirectiveBulkRequest : AgentBulkRequest
{
	/// <summary>The instruction (<c>directive</c>).</summary>
	[JsonPropertyName("directive")]
	public required AgentDirective Directive { get; init; }
}
