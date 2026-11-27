namespace Tenable.Api.Test.Core;

/// <summary>Validation and defaults of the five options classes and their shared base.</summary>
public class OptionsTests
{
	private const string Thumbprint = "AB:CD:EF:01:23:45:67:89:ab:cd:ef:01:23:45:67:89:AB:CD:EF:01:23:45:67:89:AB:CD:EF:01:23:45:67:89";

	/// <summary>Valid options of every client, keyed by name.</summary>
	private static TenableClientOptions Valid(string client) => client switch
	{
		"Asm" => new TenableAsmClientOptions { ApiKey = "k" },
		"Cloud" => new TenableCloudClientOptions { AccessKey = "a", SecretKey = "s" },
		"IdentityExposure" => new TenableIdentityExposureClientOptions { BaseUrl = "https://contoso.tenable.ad", ApiKey = "k" },
		"Enclave" => new TenableEnclaveClientOptions { BaseUrl = "https://enclave.test/", ApiKey = "k" },
		_ => new TenableDownloadsClientOptions { BearerToken = "t" }
	};

	public static TheoryData<string> Clients => ["Asm", "Cloud", "IdentityExposure", "Enclave", "Downloads"];

	public static TheoryData<string, Action<TenableClientOptions>> InvalidCommonOptions => new()
	{
		{ "BaseUrl", o => o.BaseUrl = "tenable.test/x" },
		{ "BaseUrl", o => o.BaseUrl = "/relative/path" },
		{ "BaseUrl", o => o.BaseUrl = "ftp://tenable.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://analyst:secret@tenable.test/" },
		{ "BaseUrl", o => o.BaseUrl = "https://tenable.test/?api_key=x" },
		{ "BaseUrl", o => o.BaseUrl = "https://tenable.test/#top" },
		{ "TrustedServerCertificateThumbprint", o => o.TrustedServerCertificateThumbprint = "ABCD" },
		{ "MaxRetries", o => o.MaxRetries = -1 },
		{ "Timeout", o => o.Timeout = TimeSpan.Zero },
		{ "Timeout", o => o.Timeout = TimeSpan.MaxValue },
		{ "RetryBaseDelay", o => o.RetryBaseDelay = TimeSpan.FromTicks(-1) },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.Zero },
		{ "MaxRetryDelay", o => o.MaxRetryDelay = TimeSpan.FromDays(30) }
	};

	[Theory]
	[MemberData(nameof(InvalidCommonOptions))]
	public void Validate_RejectsInvalidCommonOptions_ForEveryClient(string parameter, Action<TenableClientOptions> tweak)
	{
		foreach (var client in Clients)
		{
			var options = Valid(client);
			tweak(options);

			var act = options.Validate;

			act.Should().Throw<ArgumentException>(client).Which.ParamName.Should().Be(parameter, client);
		}
	}

	public static TheoryData<string, TenableClientOptions> MissingCredentials => new()
	{
		{ "ApiKey", new TenableAsmClientOptions() },
		{ "ApiKey", new TenableAsmClientOptions { ApiKey = " " } },
		{ "AccessKey", new TenableCloudClientOptions { SecretKey = "s" } },
		{ "SecretKey", new TenableCloudClientOptions { AccessKey = "a" } },
		{ "SecretKey", new TenableCloudClientOptions { AccessKey = "a", SecretKey = "" } },
		{ "ApiKey", new TenableIdentityExposureClientOptions { BaseUrl = "https://contoso.tenable.ad" } },
		{ "ApiKey", new TenableEnclaveClientOptions { BaseUrl = "https://enclave.test" } },
		{ "BearerToken", new TenableDownloadsClientOptions() },
		{ "BaseUrl", new TenableIdentityExposureClientOptions { ApiKey = "k" } },
		{ "BaseUrl", new TenableEnclaveClientOptions { ApiKey = "k", BaseUrl = " " } },
		// A line break or other control character cannot travel in a header (a CR LF hung the request until the timeout).
		{ "ApiKey", new TenableAsmClientOptions { ApiKey = "key\r\nX-Injected: yes" } },
		{ "SecretKey", new TenableCloudClientOptions { AccessKey = "a", SecretKey = "s\n" } },
		{ "AccessKey", new TenableCloudClientOptions { AccessKey = "a\u0000", SecretKey = "s" } },
		{ "BearerToken", new TenableDownloadsClientOptions { BearerToken = "t\tu" } }
	};

	[Theory]
	[MemberData(nameof(MissingCredentials))]
	public void Validate_NamesTheMissingSetting(string parameter, TenableClientOptions options)
	{
		var act = options.Validate;

		act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be(parameter);
	}

	[Fact]
	public void Validate_ARequiredBaseUrl_SaysSo()
	{
		var act = new TenableEnclaveClientOptions { ApiKey = "k" }.Validate;

		act.Should().Throw<ArgumentException>().WithMessage("BaseUrl is required for this client.*");
	}

	public static TheoryData<Action<TenableClientOptions>> ValidCommonOptions => new()
	{
		o => { },
		o => o.BaseUrl = "http://tenable.test/prefix/",
		o => o.BaseUrl = "https://tenable.test:8443",
		o => o.TrustedServerCertificateThumbprint = Thumbprint,
		o => o.TrustedServerCertificateThumbprint = " ",
		o => (o.MaxRetries, o.RetryBaseDelay) = (0, TimeSpan.Zero),
		o => (o.Timeout, o.MaxRetryDelay) = (TimeSpan.FromMilliseconds(int.MaxValue), TimeSpan.FromMilliseconds(int.MaxValue))
	};

	[Theory]
	[MemberData(nameof(ValidCommonOptions))]
	public void Validate_AcceptsValidOptions_ForEveryClient(Action<TenableClientOptions> tweak)
	{
		foreach (var client in Clients)
		{
			var options = Valid(client);
			tweak(options);

			var act = options.Validate;

			act.Should().NotThrow(client);
		}
	}

	[Theory]
	[InlineData("Asm", "https://asm.cloud.tenable.com/api/1.0/")]
	[InlineData("Cloud", "https://cloud.tenable.com/")]
	[InlineData("Downloads", "https://www.tenable.com/downloads/api/v2/")]
	public void EmptyBaseUrl_UsesTheClientsDefault(string client, string expected)
	{
		var options = Valid(client);
		options.EffectiveBaseUrl.Should().Be(expected);
		options.BaseUrl = " ";
		options.EffectiveBaseUrl.Should().Be(expected);
		options.BaseUrl = "https://fedcloud.tenable.com";
		options.EffectiveBaseUrl.Should().Be("https://fedcloud.tenable.com");
	}

	[Fact]
	public void Defaults_AreDocumentedValues()
	{
		TenableAsmClientOptions.DefaultAsmBaseUrl.Should().Be("https://asm.cloud.tenable.com/api/1.0/");
		TenableCloudClientOptions.DefaultCloudBaseUrl.Should().Be("https://cloud.tenable.com/");
		TenableDownloadsClientOptions.DefaultDownloadsBaseUrl.Should().Be("https://www.tenable.com/downloads/api/v2/");
		new TenableIdentityExposureClientOptions().EffectiveBaseUrl.Should().BeEmpty();
		new TenableEnclaveClientOptions().EffectiveBaseUrl.Should().BeEmpty();

		var options = new TenableCloudClientOptions();
		options.BaseUrl.Should().BeNull();
		options.Timeout.Should().Be(TimeSpan.FromSeconds(100));
		options.MaxRetries.Should().Be(3);
		options.RetryBaseDelay.Should().Be(TimeSpan.FromSeconds(1));
		options.MaxRetryDelay.Should().Be(TimeSpan.FromSeconds(60));
		options.IsReadOnly.Should().BeFalse();
		options.Logger.Should().BeNull();
		options.ServerCertificateValidationCallback.Should().BeNull();
		options.TrustedServerCertificateThumbprint.Should().BeNull();
	}

	public static TheoryData<TenableClientOptions, string, string> AuthenticationHeaders => new()
	{
		{ new TenableAsmClientOptions { ApiKey = "asm-key" }, "Authorization", "asm-key" },
		{ new TenableCloudClientOptions { AccessKey = "ak", SecretKey = "sk" }, "X-ApiKeys", "accessKey=ak;secretKey=sk" },
		{ new TenableIdentityExposureClientOptions { ApiKey = "ie-key" }, "x-api-key", "ie-key" },
		{ new TenableEnclaveClientOptions { ApiKey = "enclave-key" }, "x-apikey", "enclave-key" },
		{ new TenableDownloadsClientOptions { BearerToken = "token" }, "Authorization", "Bearer token" }
	};

	[Theory]
	[MemberData(nameof(AuthenticationHeaders))]
	public void AuthenticationHeaders_AreOneHeaderPerClient(TenableClientOptions options, string name, string value)
		=> options.AuthenticationHeaders().Select(h => (h.Key, h.Value)).Should().Equal((name, value));

	[Fact]
	public void ToString_NeverShowsCredentials()
	{
		TenableClientOptions[] all =
		[
			new TenableAsmClientOptions { ApiKey = "secret-1" },
			new TenableCloudClientOptions { AccessKey = "secret-2", SecretKey = "secret-3" },
			new TenableIdentityExposureClientOptions { ApiKey = "secret-4" },
			new TenableEnclaveClientOptions { ApiKey = "secret-5" },
			new TenableDownloadsClientOptions { BearerToken = "secret-6" }
		];

		all.Select(o => o.ToString()).Should().NotContain(s => s!.Contains("secret", StringComparison.Ordinal));
	}
}
