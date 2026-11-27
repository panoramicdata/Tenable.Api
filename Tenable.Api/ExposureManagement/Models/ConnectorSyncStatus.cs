using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The outcome of a connector sync.</summary>
public enum ConnectorSyncStatus
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Succeeded (<c>SUCCEEDED</c>).</summary>
	[JsonStringEnumMemberName("SUCCEEDED")]
	Succeeded,

	/// <summary>Failed (<c>FAILED</c>).</summary>
	[JsonStringEnumMemberName("FAILED")]
	Failed
}
