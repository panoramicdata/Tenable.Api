using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A PCI attestation status to filter on.</summary>
public enum AttestationStatusType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>In progress (<c>IN_PROGRESS</c>).</summary>
	[JsonStringEnumMemberName("IN_PROGRESS")]
	InProgress,

	/// <summary>Needs additional work (<c>NEEDS_WORK</c>).</summary>
	[JsonStringEnumMemberName("NEEDS_WORK")]
	NeedsWork,

	/// <summary>Under review (<c>IN_REVIEW</c>).</summary>
	[JsonStringEnumMemberName("IN_REVIEW")]
	InReview,

	/// <summary>Additional information requested for one or more disputes (<c>INFO_REQUESTED</c>).</summary>
	[JsonStringEnumMemberName("INFO_REQUESTED")]
	InfoRequested,

	/// <summary>Additional information provided, not yet reviewed (<c>INFO_PROVIDED</c>).</summary>
	[JsonStringEnumMemberName("INFO_PROVIDED")]
	InfoProvided,

	/// <summary>Failed review (<c>FAILED</c>).</summary>
	[JsonStringEnumMemberName("FAILED")]
	Failed,

	/// <summary>Passed review (<c>PASSED</c>).</summary>
	[JsonStringEnumMemberName("PASSED")]
	Passed,

	/// <summary>No longer active (<c>CLOSED</c>).</summary>
	[JsonStringEnumMemberName("CLOSED")]
	Closed
}
