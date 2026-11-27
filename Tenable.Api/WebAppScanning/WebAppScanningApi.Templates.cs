using Tenable.Api.WebAppScanning.Interfaces;

namespace Tenable.Api.WebAppScanning;

public sealed partial class WebAppScanningApi
{
	/// <summary>Tenable-provided and user-defined templates.</summary>
	public IWasTemplates Templates => field ??= Client.For<IWasTemplates>();
}
