using System.Net;

namespace Tenable.Api.Test.Support;

/// <summary>
/// Creates any of the Tenable clients over a <see cref="StubHandler"/>, with fake credentials and no retries, and runs one
/// call against a canned response.
/// </summary>
internal static class TestClient
{
	/// <summary>The base URL of every test client but ASM.</summary>
	public const string BaseUrl = "https://tenable.test/";

	/// <summary>The ASM test base URL; its path prefix proves endpoint paths are appended, not rooted.</summary>
	public const string AsmBaseUrl = BaseUrl + "api/1.0/";

	public const string AsmApiKey = "fake-asm-key";
	public const string CloudApiKeys = "accessKey=fake-access;secretKey=fake-secret";
	public const string IdentityExposureApiKey = "fake-ie-key";
	public const string EnclaveApiKey = "fake-enclave-key";
	public const string DownloadsAuthorization = "Bearer fake-token";

	/// <summary>The base URL a client of type <typeparamref name="TClient"/> is created with.</summary>
	public static string BaseUrlOf<TClient>() where TClient : TenableClientBase
		=> typeof(TClient) == typeof(TenableAsmClient) ? AsmBaseUrl : BaseUrl;

	/// <summary>The authentication header a client of type <typeparamref name="TClient"/> sends, as (name, value).</summary>
	public static (string Name, string Value) AuthenticationOf(Type clientType)
		=> clientType.Name switch
		{
			nameof(TenableAsmClient) => ("Authorization", AsmApiKey),
			nameof(TenableCloudClient) => ("X-ApiKeys", CloudApiKeys),
			nameof(TenableIdentityExposureClient) => ("x-api-key", IdentityExposureApiKey),
			nameof(TenableEnclaveClient) => ("x-apikey", EnclaveApiKey),
			nameof(TenableDownloadsClient) => ("Authorization", DownloadsAuthorization),
			_ => throw new ArgumentOutOfRangeException(nameof(clientType), clientType, "Not a Tenable client.")
		};

	/// <summary>Creates a client of type <typeparamref name="TClient"/> sending through <paramref name="transport"/>.</summary>
	public static TClient Create<TClient>(HttpMessageHandler transport, Action<TenableClientOptionsBase>? tweak = null)
		where TClient : TenableClientBase
	{
		TenableClientBase client = typeof(TClient).Name switch
		{
			nameof(TenableAsmClient) => new TenableAsmClient(Tweaked(new TenableAsmClientOptions { BaseUrl = AsmBaseUrl, ApiKey = AsmApiKey }, tweak), transport),
			nameof(TenableCloudClient) => new TenableCloudClient(Tweaked(new TenableCloudClientOptions { BaseUrl = BaseUrl, AccessKey = "fake-access", SecretKey = "fake-secret" }, tweak), transport),
			nameof(TenableIdentityExposureClient) => new TenableIdentityExposureClient(Tweaked(new TenableIdentityExposureClientOptions { BaseUrl = BaseUrl, ApiKey = IdentityExposureApiKey }, tweak), transport),
			nameof(TenableEnclaveClient) => new TenableEnclaveClient(Tweaked(new TenableEnclaveClientOptions { BaseUrl = BaseUrl, ApiKey = EnclaveApiKey }, tweak), transport),
			_ => new TenableDownloadsClient(Tweaked(new TenableDownloadsClientOptions { BaseUrl = BaseUrl, BearerToken = "fake-token" }, tweak), transport)
		};
		return (TClient)client;
	}

	public static StubHandler Stub(string json, HttpStatusCode status = HttpStatusCode.OK)
	{
		var stub = new StubHandler();
		stub.Enqueue(status, json);
		return stub;
	}

	/// <summary>Runs <paramref name="call"/> against <paramref name="response"/> and returns the one request it sent.</summary>
	public static async Task<RecordedCall> CaptureAsync<TClient>(Func<TClient, CancellationToken, Task> call, string response)
		where TClient : TenableClientBase
	{
		var stub = Stub(response);
		using var client = Create<TClient>(stub);
		await call(client, TestContext.Current.CancellationToken);
		var recorded = stub.Calls.Should().ContainSingle().Subject;
		var (name, value) = AuthenticationOf(typeof(TClient));
		recorded.Header(name).Should().Be(value, "every request carries the client's authentication header");
		return recorded;
	}

	/// <summary>Runs <paramref name="call"/> against <paramref name="response"/> and returns what it read.</summary>
	public static async Task<T> ReadAsync<TClient, T>(Func<TClient, CancellationToken, Task<T>> call, string response)
		where TClient : TenableClientBase
	{
		using var client = Create<TClient>(Stub(response));
		return await call(client, TestContext.Current.CancellationToken);
	}

	/// <summary>Asserts that <paramref name="call"/> raises <see cref="TenableApiException"/> for an error response.</summary>
	public static async Task ShouldFailAsync<TClient>(Func<TClient, CancellationToken, Task> call, HttpStatusCode status, string response, string message)
		where TClient : TenableClientBase
	{
		using var client = Create<TClient>(Stub(response, status));
		var thrown = await FluentActions.Awaiting(() => call(client, TestContext.Current.CancellationToken)).Should().ThrowAsync<TenableApiException>();
		thrown.Which.StatusCode.Should().Be(status);
		thrown.Which.Message.Should().Be(message);
	}

	private static TOptions Tweaked<TOptions>(TOptions options, Action<TenableClientOptionsBase>? tweak)
		where TOptions : TenableClientOptionsBase
	{
		options.MaxRetries = 0;
		tweak?.Invoke(options);
		return options;
	}
}
