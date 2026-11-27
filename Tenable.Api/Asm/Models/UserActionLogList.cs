using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of ASM user action logs (<c>POST user-action-logs</c>).</summary>
public sealed class UserActionLogList
{
	/// <summary>The log items (<c>list</c>).</summary>
	[JsonPropertyName("list")]
	public IReadOnlyList<UserActionLog> Items { get; init; } = [];

	/// <summary>How many log items match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
