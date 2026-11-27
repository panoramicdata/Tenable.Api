using System.Reflection;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureClientTests
{
	[Fact]
	public void Groups_AreCreatedOnceAndCached()
	{
		using var client = TestClient.Create<TenableIdentityExposureClient>(new StubHandler());
		var groups = typeof(TenableIdentityExposureClient).GetProperties(BindingFlags.Public | BindingFlags.Instance)
			.Where(p => p.PropertyType.Namespace == "Tenable.Api.IdentityExposure.Interfaces")
			.ToList();

		groups.Should().HaveCount(35, "there is one group per Identity Exposure category");
		foreach (var group in groups)
		{
			var first = group.GetValue(client);
			first.Should().NotBeNull();
			group.GetValue(client).Should().BeSameAs(first, "{0} is created on first use and then reused", group.Name);
		}
	}

	[Fact]
	public void Client_WithoutHandler_CreatesItsOwnTransport()
	{
		using var client = new TenableIdentityExposureClient(new TenableIdentityExposureClientOptions { BaseUrl = "https://customer.tenable.ad", ApiKey = "fake-ie-key" });

		client.BaseAddress.Should().Be(new Uri("https://customer.tenable.ad/"));
	}

	[Fact]
	public void Client_WithoutBaseUrl_IsRejected()
		=> FluentActions.Invoking(() => new TenableIdentityExposureClient(new TenableIdentityExposureClientOptions { ApiKey = "fake-ie-key" }))
			.Should().Throw<ArgumentException>()
			.Which.ParamName.Should().Be("BaseUrl");
}
