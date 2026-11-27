using Tenable.Api.Asm.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableAsmClient
{
	/// <summary>The AWS keys (integrations) of the business.</summary>
	public IAsmAwsKeys AwsKeys => field ??= For<IAsmAwsKeys>();

	/// <summary>The Microsoft Azure keys (integrations) of the business.</summary>
	public IAsmAzureKeys AzureKeys => field ??= For<IAsmAzureKeys>();

	/// <summary>The Cloudflare keys (integrations) of the business.</summary>
	public IAsmCloudflareKeys CloudflareKeys => field ??= For<IAsmCloudflareKeys>();

	/// <summary>The Google Cloud keys (integrations) of the business.</summary>
	public IAsmGcpKeys GcpKeys => field ??= For<IAsmGcpKeys>();
}
