using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The kind of Container Security scanner.</summary>
public enum ContainerScannerType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>A scanner that scans images, from a registry or a pipeline.</summary>
	[JsonStringEnumMemberName("CONSEC_SCANNER")]
	ConsecScanner,

	/// <summary>A scanner that assesses a Kubernetes cluster's deployments.</summary>
	[JsonStringEnumMemberName("DEPLOYMENT_ASSESSMENT_SCANNER")]
	DeploymentAssessmentScanner
}
