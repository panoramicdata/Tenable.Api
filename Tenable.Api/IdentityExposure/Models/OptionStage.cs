using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Which checker or attack type options to list: those applied, or those staged and not yet committed.</summary>
public enum OptionStage
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>The options applied (committed) to the profile.</summary>
	[JsonStringEnumMemberName("0")]
	Applied,

	/// <summary>The options staged and not yet committed.</summary>
	[JsonStringEnumMemberName("1")]
	Staged
}
