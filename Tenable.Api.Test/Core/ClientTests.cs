using System.Net;
using Tenable.Api.Models;

namespace Tenable.Api.Test.Core;

/// <summary>Construction, authentication, base addresses and disposal of the five clients.</summary>
public class ClientTests
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	private sealed class TrackingHandler : HttpMessageHandler
	{
		public bool Disposed { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("""{"name":"x"}"""), RequestMessage = request });
		}

		protected override void Dispose(bool disposing)
		{
			Disposed = true;
			base.Dispose(disposing);
		}
	}

	/// <summary>Each client's two constructors, as (with its own transport, with a given handler).</summary>
	public static TheoryData<string, Func<TenableClientBase>, Func<HttpMessageHandler, TenableClientBase>> Constructors => new()
	{
		{ "https://asm.cloud.tenable.com/api/1.0/", () => new TenableAsmClient(new TenableAsmClientOptions { ApiKey = "k" }), h => new TenableAsmClient(new TenableAsmClientOptions { ApiKey = "k" }, h) },
		{ "https://cloud.tenable.com/", () => new TenableCloudClient(new TenableCloudClientOptions { AccessKey = "a", SecretKey = "s" }), h => new TenableCloudClient(new TenableCloudClientOptions { AccessKey = "a", SecretKey = "s" }, h) },
		{ "https://contoso.tenable.ad/", () => new TenableIdentityExposureClient(new TenableIdentityExposureClientOptions { BaseUrl = "https://contoso.tenable.ad", ApiKey = "k" }), h => new TenableIdentityExposureClient(new TenableIdentityExposureClientOptions { BaseUrl = "https://contoso.tenable.ad", ApiKey = "k" }, h) },
		{ "https://enclave.test/sc/", () => new TenableEnclaveClient(new TenableEnclaveClientOptions { BaseUrl = "https://enclave.test/sc", ApiKey = "k" }), h => new TenableEnclaveClient(new TenableEnclaveClientOptions { BaseUrl = "https://enclave.test/sc", ApiKey = "k" }, h) },
		{ "https://www.tenable.com/downloads/api/v2/", () => new TenableDownloadsClient(new TenableDownloadsClientOptions { BearerToken = "t" }), h => new TenableDownloadsClient(new TenableDownloadsClientOptions { BearerToken = "t" }, h) }
	};

	[Theory]
	[MemberData(nameof(Constructors))]
	public void BothConstructors_CreateAClient_AtTheEffectiveBaseAddress(string baseAddress, Func<TenableClientBase> own, Func<HttpMessageHandler, TenableClientBase> given)
	{
		using var withOwnTransport = own();
		using var withGivenHandler = given(new StubHandler());

		withOwnTransport.BaseAddress.AbsoluteUri.Should().Be(baseAddress);
		withGivenHandler.BaseAddress.AbsoluteUri.Should().Be(baseAddress);
	}

	[Fact]
	public void Constructors_RequireArguments()
	{
		var handler = new StubHandler();
		Action[] nullOptions =
		[
			() => _ = new TenableAsmClient(null!),
			() => _ = new TenableAsmClient(null!, handler),
			() => _ = new TenableCloudClient(null!),
			() => _ = new TenableCloudClient(null!, handler),
			() => _ = new TenableIdentityExposureClient(null!),
			() => _ = new TenableIdentityExposureClient(null!, handler),
			() => _ = new TenableEnclaveClient(null!),
			() => _ = new TenableEnclaveClient(null!, handler),
			() => _ = new TenableDownloadsClient(null!),
			() => _ = new TenableDownloadsClient(null!, handler)
		];

		nullOptions.Should().AllSatisfy(a => a.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("options"));
		FluentActions.Invoking(() => new TenableCloudClient(new TenableCloudClientOptions { AccessKey = "a", SecretKey = "s" }, null!))
			.Should().Throw<ArgumentNullException>().Which.ParamName.Should().Be("innerHandler");
	}

	[Fact]
	public void Constructors_ValidateOptions_BeforeCreatingATransport()
	{
		FluentActions.Invoking(() => new TenableCloudClient(new TenableCloudClientOptions { AccessKey = "a" }))
			.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("SecretKey");
		FluentActions.Invoking(() => new TenableEnclaveClient(new TenableEnclaveClientOptions { ApiKey = "k" }, new StubHandler()))
			.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("BaseUrl");
	}

	[Theory]
	[InlineData("https://tenable.test", "https://tenable.test/")]
	[InlineData("https://tenable.test/", "https://tenable.test/")]
	[InlineData("http://proxy.test/tenable", "http://proxy.test/tenable/")]
	[InlineData("  https://tenable.test/x  ", "https://tenable.test/x/")]
	[InlineData("https://tenable.test/x/ ", "https://tenable.test/x/")]
	public void BaseAddress_AlwaysEndsWithOneSlash(string baseUrl, string expected)
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler(), o => o.BaseUrl = baseUrl);

		client.BaseAddress.AbsoluteUri.Should().Be(expected);
	}

	[Theory]
	[InlineData(typeof(TenableAsmClient))]
	[InlineData(typeof(TenableCloudClient))]
	[InlineData(typeof(TenableIdentityExposureClient))]
	[InlineData(typeof(TenableEnclaveClient))]
	[InlineData(typeof(TenableDownloadsClient))]
	public async Task EveryRequest_CarriesTheClientsAuthenticationHeader_ReplacingAnySetByTheCaller(Type clientType)
	{
		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.OK);
		stub.Enqueue(HttpStatusCode.OK);
		using var client = Create(clientType, stub);
		var (name, value) = TestClient.AuthenticationOf(clientType);

		await client.For<IProbe>().GetAsync("1", Ct);
		await client.For<IProbe>().GetWithHeaderAsync("forged", "forged", Ct);

		stub.Calls.Should().AllSatisfy(c => c.Header(name).Should().Be(value));
		stub.Calls.Should().AllSatisfy(c => c.Uri.ToString().Should().NotContain("fake"));
	}

	private static TenableClientBase Create(Type clientType, HttpMessageHandler handler)
		=> clientType.Name switch
		{
			nameof(TenableAsmClient) => TestClient.Create<TenableAsmClient>(handler),
			nameof(TenableCloudClient) => TestClient.Create<TenableCloudClient>(handler),
			nameof(TenableIdentityExposureClient) => TestClient.Create<TenableIdentityExposureClient>(handler),
			nameof(TenableEnclaveClient) => TestClient.Create<TenableEnclaveClient>(handler),
			_ => TestClient.Create<TenableDownloadsClient>(handler)
		};

	[Fact]
	public async Task Retries_ReplayJsonFormAndMultipartBodies_AndLogNoCredentials()
	{
		var logger = new CapturingLogger();
		var stub = new StubHandler();
		for (var i = 0; i < 3; i++)
		{
			stub.Enqueue(HttpStatusCode.TooManyRequests);
			stub.Enqueue(HttpStatusCode.OK);
		}

		using var client = TestClient.Create<TenableCloudClient>(stub, o => (o.MaxRetries, o.RetryBaseDelay, o.Logger) = (1, TimeSpan.Zero, logger));
		var probe = client.For<IProbe>();

		await probe.PostAsync("probe", new Dictionary<string, string?> { ["name"] = "x" }, Ct);
		await probe.PostFormAsync(new ProbeForm { Name = "x" }, Ct);
		await probe.UploadAsync(new ProbeUpload { File = new TenableFile("a.csv", "a"u8.ToArray()), Classification = "c" }, Ct);

		stub.Calls.Select(c => c.Body).Should().Equal("""{"name":"x"}""", """{"name":"x"}""", "name=x", "name=x", null, null);
		stub.Calls.Skip(4).Should().AllSatisfy(c => c.Parts.Select(p => p.Text).Should().Equal("a", "c"));
		logger.Messages.Should().HaveCount(9).And.NotContain(m => m.Contains("fake-", StringComparison.Ordinal));
	}

	[Fact]
	public async Task ARedirectTheTransportDoesNotFollow_IsRaisedAsAnError()
	{
		using var client = TestClient.Create<TenableCloudClient>(TestClient.Stub("", HttpStatusCode.Found));

		var thrown = await FluentActions.Awaiting(() => client.For<IProbe>().GetAsync("5", Ct)).Should().ThrowAsync<TenableApiException>();

		thrown.Which.StatusCode.Should().Be(HttpStatusCode.Found);
		thrown.Which.Message.Should().Be("HTTP 302 (Found)");
	}

	[Fact]
	public void CloudProductGroups_AreCreatedOnce_OverTheClient()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());

		client.VulnerabilityManagement.Should().BeSameAs(client.VulnerabilityManagement);
		client.Platform.Should().BeSameAs(client.Platform);
		client.WebAppScanning.Should().BeSameAs(client.WebAppScanning);
		client.Mssp.Should().BeSameAs(client.Mssp);
		client.ExposureManagement.Should().BeSameAs(client.ExposureManagement);
		client.PciAsv.Should().BeSameAs(client.PciAsv);
		new object[]
		{
			client.VulnerabilityManagement.Client,
			client.Platform.Client,
			client.WebAppScanning.Client,
			client.Mssp.Client,
			client.ExposureManagement.Client,
			client.PciAsv.Client
		}.Should().AllSatisfy(c => c.Should().BeSameAs(client));
	}

	[Fact]
	public async Task DisposingTheClient_DisposesTheTransport_AndIsIdempotent()
	{
		var handler = new TrackingHandler();
		var client = TestClient.Create<TenableEnclaveClient>(handler);
		var probe = client.For<IProbe>();

		(await probe.GetAsync("x", Ct)).Name.Should().Be("x");
		client.Dispose();
		client.Dispose();
		var act = () => probe.GetAsync("x", Ct);

		handler.Disposed.Should().BeTrue();
		await act.Should().ThrowAsync<ObjectDisposedException>();
	}
}
