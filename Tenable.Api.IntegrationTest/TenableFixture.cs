using Microsoft.Extensions.Configuration;

namespace Tenable.Api.IntegrationTest;

/// <summary>
/// Shared live clients, one per Tenable API, configured from user secrets or environment variables (see docs/TESTING.md).
/// Every client is read-only: the tenants these tests run against are real and cannot be reset, so live tests only read.
/// A client whose settings are missing fails its tests with a message naming the setting; it never skips.
/// </summary>
public sealed class TenableFixture : IDisposable
{
	private readonly Lazy<TenableAsmClient> _asm;
	private readonly Lazy<TenableCloudClient> _cloud;
	private readonly Lazy<TenableIdentityExposureClient> _identityExposure;
	private readonly Lazy<TenableEnclaveClient> _enclave;
	private readonly Lazy<TenableDownloadsClient> _downloads;

	public TenableFixture()
	{
		Configuration = new ConfigurationBuilder()
			.AddUserSecrets<TenableFixture>()
			.AddEnvironmentVariables()
			.Build();
		_asm = new(() => new TenableAsmClient(Common(new TenableAsmClientOptions { ApiKey = Required("Tenable:Asm:ApiKey") }, "Asm")));
		_cloud = new(() => new TenableCloudClient(Common(new TenableCloudClientOptions { AccessKey = Required("Tenable:Cloud:AccessKey"), SecretKey = Required("Tenable:Cloud:SecretKey") }, "Cloud")));
		_identityExposure = new(() => new TenableIdentityExposureClient(Common(new TenableIdentityExposureClientOptions { BaseUrl = Required("Tenable:IdentityExposure:BaseUrl"), ApiKey = Required("Tenable:IdentityExposure:ApiKey") }, "IdentityExposure")));
		_enclave = new(() => new TenableEnclaveClient(Common(new TenableEnclaveClientOptions { BaseUrl = Required("Tenable:Enclave:BaseUrl"), ApiKey = Required("Tenable:Enclave:ApiKey") }, "Enclave")));
		_downloads = new(() => new TenableDownloadsClient(Common(new TenableDownloadsClientOptions { BearerToken = Required("Tenable:Downloads:BearerToken") }, "Downloads")));
	}

	public IConfiguration Configuration { get; }

	public TenableAsmClient Asm => _asm.Value;

	public TenableCloudClient Cloud => _cloud.Value;

	public TenableIdentityExposureClient IdentityExposure => _identityExposure.Value;

	public TenableEnclaveClient Enclave => _enclave.Value;

	public TenableDownloadsClient Downloads => _downloads.Value;

	private TOptions Common<TOptions>(TOptions options, string section)
		where TOptions : TenableClientOptionsBase
	{
		if (Configuration[$"Tenable:{section}:BaseUrl"] is { Length: > 0 } baseUrl)
		{
			options.BaseUrl = baseUrl;
		}

		options.TrustedServerCertificateThumbprint = Configuration[$"Tenable:{section}:TrustedServerCertificateThumbprint"];
		options.IsReadOnly = true;
		options.MaxRetries = 2;
		return options;
	}

	private string Required(string key)
		=> Configuration[key] is { Length: > 0 } value
			? value
			: throw new InvalidOperationException(
				$"Integration tests need '{key}'. Set it with 'dotnet user-secrets set {key} <value> --project Tenable.Api.IntegrationTest', "
				+ $"or as the environment variable {key.Replace(":", "__", StringComparison.Ordinal)}. See docs/TESTING.md.");

	public void Dispose()
	{
		DisposeIfCreated(_asm);
		DisposeIfCreated(_cloud);
		DisposeIfCreated(_identityExposure);
		DisposeIfCreated(_enclave);
		DisposeIfCreated(_downloads);
	}

	private static void DisposeIfCreated<T>(Lazy<T> client)
		where T : IDisposable
	{
		if (client.IsValueCreated)
		{
			client.Value.Dispose();
		}
	}
}
