using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The OT product an OT connector connects.</summary>
public enum OtConnectorSubType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Tenable OT Security Industrial Core Platform (<c>icp</c>).</summary>
	[JsonStringEnumMemberName("icp")]
	Icp,

	/// <summary>Tenable OT Security Enterprise Manager (<c>em</c>).</summary>
	[JsonStringEnumMemberName("em")]
	Em
}
