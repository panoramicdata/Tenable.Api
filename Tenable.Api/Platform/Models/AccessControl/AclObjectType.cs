using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The kind of object whose access control list <c>permissions/{object_type}/{object_id}</c> manages.</summary>
public enum AclObjectType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>An agent group (<c>agent-group</c>).</summary>
	[JsonStringEnumMemberName("agent-group")]
	AgentGroup,

	/// <summary>A scan policy (<c>policy</c>).</summary>
	[JsonStringEnumMemberName("policy")]
	Policy,

	/// <summary>A scan (<c>scan</c>).</summary>
	[JsonStringEnumMemberName("scan")]
	Scan,

	/// <summary>A scanner (<c>scanner</c>).</summary>
	[JsonStringEnumMemberName("scanner")]
	Scanner,

	/// <summary>A scanner group (<c>scanner-pool</c>).</summary>
	[JsonStringEnumMemberName("scanner-pool")]
	ScannerPool
}
