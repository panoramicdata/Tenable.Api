using System.Net;
using Tenable.Api.Handlers;

namespace Tenable.Api.Test.Core;

public class ReadOnlyHandlerTests
{
	private const string Base = "https://tenable.test/api/1.0/";

	/// <summary>The read-only POSTs of these tests: one literal path and one with a placeholder.</summary>
	private static bool IsReadOnlyPost(string relativePath) => relativePath is "tags/search" || relativePath.StartsWith("source/", StringComparison.Ordinal);

	/// <summary>The GET of these tests that changes something.</summary>
	private static bool IsSideEffectGet(string relativePath) => relativePath is "keys/regenerate";

	private static HandlerHarness Harness() => new(new ReadOnlyHandler(new Uri(Base), IsReadOnlyPost, IsSideEffectGet));

	private static async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path)
	{
		using var harness = Harness();
		harness.Stub.Enqueue(HttpStatusCode.OK);
		return await harness.SendAsync(method, Base + path);
	}

	[Theory]
	[InlineData("GET", "assets")]
	[InlineData("HEAD", "assets")]
	[InlineData("GET", "tag/5/delete")]
	[InlineData("POST", "tags/search")]
	[InlineData("POST", "tags/search/")]
	[InlineData("POST", "tags/search?limit=0")]
	[InlineData("POST", "source/a%2Fb")]
	[InlineData("GET", "keys")]
	[InlineData("GET", "keys/regenerate/x")]
	public async Task Allows_ReadOnlyOperations(string method, string path)
	{
		using var response = await SendAsync(new HttpMethod(method), path);

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Theory]
	[InlineData("PATCH", "tags/search")]
	[InlineData("DELETE", "tags/search")]
	[InlineData("PUT", "tags/search")]
	[InlineData("OPTIONS", "tags/search")]
	[InlineData("POST", "tag/create")]
	[InlineData("POST", "Tags/Search")]
	[InlineData("POST", "TAGS/SEARCH")]
	[InlineData("POST", "tags/search/x")]
	[InlineData("POST", "tags/search/../../tag/create")]
	[InlineData("POST", "tags%2Fsearch")]
	[InlineData("GET", "keys/regenerate")]
	[InlineData("GET", "keys/regenerate/")]
	[InlineData("HEAD", "keys/regenerate")]
	public async Task Refuses_EverythingElse_WithoutTheQuery(string method, string path)
	{
		var act = () => SendAsync(new HttpMethod(method), path + "?secret=1");

		var thrown = await act.Should().ThrowAsync<TenableReadOnlyException>();
		thrown.Which.Method.Should().Be(method);
		thrown.Which.Path.Should().NotContain("?").And.NotContain("secret");
	}

	[Theory]
	[InlineData("https://tenable.test/tags/search")]
	[InlineData("https://tenable.test/api/1.0tags/search")]
	[InlineData("https://other.test/api/1.0/tags/search")]
	[InlineData("http://tenable.test/api/1.0/tags/search")]
	[InlineData("https://tenable.test:8443/api/1.0/tags/search")]
	public async Task Refuses_APostOutsideTheBaseAddress(string url)
	{
		using var harness = Harness();

		var act = () => harness.SendAsync(HttpMethod.Post, url + "?q=x");

		var thrown = await act.Should().ThrowAsync<TenableReadOnlyException>();
		thrown.Which.Path.Should().Be(url);
		thrown.Which.Message.Should().Be($"The Tenable client is read-only and refused POST {url}.");
		harness.Stub.Calls.Should().BeEmpty();
	}

	[Fact]
	public async Task Allows_APostToTheSameHost_InAnyCase()
	{
		using var harness = Harness();
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Post, "https://TENABLE.test/api/1.0/tags/search");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Fact]
	public async Task Allows_AGetOutsideTheBaseAddress()
	{
		using var harness = Harness();
		harness.Stub.Enqueue(HttpStatusCode.OK);

		using var response = await harness.SendAsync(HttpMethod.Get, "https://other.test/report");

		response.StatusCode.Should().Be(HttpStatusCode.OK);
	}

	[Fact]
	public async Task Client_IsReadOnly_RefusesBeforeSending_AndBeforeAuthenticating()
	{
		var stub = new StubHandler();
		using var client = TestClient.Create<TenableCloudClient>(stub, o => o.IsReadOnly = true);

		var act = () => client.For<IProbe>().DeleteAsync("scans/5", TestContext.Current.CancellationToken);

		var thrown = await act.Should().ThrowAsync<TenableReadOnlyException>();
		thrown.Which.Path.Should().Be("https://tenable.test/scans/5");
		thrown.Which.ToString().Should().NotContain("fake-");
		stub.Calls.Should().BeEmpty();
	}

	public static TheoryData<string> ReadOnlyClients => ["Asm", "Cloud", "IdentityExposure", "Enclave", "Downloads"];

	[Theory]
	[MemberData(nameof(ReadOnlyClients))]
	public async Task EveryClient_IsReadOnly_RefusesAnUnlistedPost(string client)
	{
		var stub = new StubHandler();
		using TenableClientBase tenable = client switch
		{
			"Asm" => TestClient.Create<TenableAsmClient>(stub, o => o.IsReadOnly = true),
			"Cloud" => TestClient.Create<TenableCloudClient>(stub, o => o.IsReadOnly = true),
			"IdentityExposure" => TestClient.Create<TenableIdentityExposureClient>(stub, o => o.IsReadOnly = true),
			"Enclave" => TestClient.Create<TenableEnclaveClient>(stub, o => o.IsReadOnly = true),
			_ => TestClient.Create<TenableDownloadsClient>(stub, o => o.IsReadOnly = true)
		};

		var act = () => tenable.For<IProbe>().PostAsync("not/a/read", new Dictionary<string, string?>(), TestContext.Current.CancellationToken);

		await act.Should().ThrowAsync<TenableReadOnlyException>();
		stub.Calls.Should().BeEmpty();
	}

	[Fact]
	public async Task Client_IsReadOnly_SendsAnAllowListedPost()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create<TenableAsmClient>(stub, o => o.IsReadOnly = true);

		await client.For<IProbe>().PostAsync("tags/search", new Dictionary<string, string?> { ["keyword"] = new string('a', 5000) }, TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.Method.Should().Be(HttpMethod.Post);
	}

	[Fact]
	public async Task Client_NotReadOnly_SendsWrites()
	{
		var stub = TestClient.Stub("{}");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		await client.For<IProbe>().DeleteAsync("scans/5", TestContext.Current.CancellationToken);

		stub.Calls.Should().ContainSingle().Which.Method.Should().Be(HttpMethod.Delete);
	}

	[Theory]
	[InlineData("scans/5/launch")]
	[InlineData("")]
	public void CloudOptions_AskEveryProduct_AndAllowNothingUnlisted(string path)
	{
		new TenableCloudClientOptions().IsReadOnlyPost(path).Should().BeFalse();
		new TenableCloudClientOptions().IsSideEffectGet(path).Should().BeFalse();
	}

	[Fact]
	public void SideEffectGets_AreListedPerClient()
	{
		new TenableIdentityExposureClientOptions().IsSideEffectGet("api/syslogs/test-message/3").Should().BeTrue();
		new TenableIdentityExposureClientOptions().IsSideEffectGet("api/syslogs/3").Should().BeFalse();
		new TenableAsmClientOptions().IsSideEffectGet("assets").Should().BeFalse();
		new TenableEnclaveClientOptions().IsSideEffectGet("scans").Should().BeFalse();
		new TenableDownloadsClientOptions().IsSideEffectGet("pages").Should().BeFalse();
	}

	[Fact]
	public void OtherOptions_AllowOnlyTheirLists()
	{
		new TenableAsmClientOptions().IsReadOnlyPost("tags/search").Should().BeTrue();
		new TenableAsmClientOptions().IsReadOnlyPost("source/add").Should().BeFalse();
		new TenableIdentityExposureClientOptions().IsReadOnlyPost("profiles").Should().BeFalse();
		new TenableEnclaveClientOptions().IsReadOnlyPost("scans").Should().BeFalse();
		new TenableDownloadsClientOptions().IsReadOnlyPost("pages").Should().BeFalse();
	}
}
