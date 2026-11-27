using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>POST user-action-logs</c>.</summary>
public sealed class UserActionLogOptions
{
	/// <summary>Only actions of this user (<c>actor_id</c>).</summary>
	[AliasAs("actor_id")]
	public int? ActorId { get; init; }

	/// <summary>How many log items to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>How many log items to return (<c>limit</c>); Tenable's default is 25.</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }
}
