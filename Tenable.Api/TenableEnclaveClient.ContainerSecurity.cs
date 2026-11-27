using Tenable.Api.Enclave.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableEnclaveClient
{
	/// <summary>Container Security images, their sources and SBOMs.</summary>
	public IEnclaveImages Images => field ??= For<IEnclaveImages>();

	/// <summary>Container Security image layers.</summary>
	public IEnclaveLayers Layers => field ??= For<IEnclaveLayers>();

	/// <summary>Software packages found in container images.</summary>
	public IEnclavePackages Packages => field ??= For<IEnclavePackages>();

	/// <summary>Vulnerabilities found in container images.</summary>
	public IEnclaveVulnerabilities Vulnerabilities => field ??= For<IEnclaveVulnerabilities>();

	/// <summary>Container Security exports, which read findings in bulk.</summary>
	public IEnclaveExports Exports => field ??= For<IEnclaveExports>();

	/// <summary>The Container Security query language: the grids searches can query, and what each can be filtered on.</summary>
	public IEnclaveQueries Queries => field ??= For<IEnclaveQueries>();

	/// <summary>Container Security scanners.</summary>
	public IEnclaveScanners Scanners => field ??= For<IEnclaveScanners>();

	/// <summary>Container Security registry scans.</summary>
	public IEnclaveScans Scans => field ??= For<IEnclaveScans>();
}
