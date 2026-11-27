using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureCategoriesTests
{
	private const string CategoryJson = """{"id": 2, "name": "User management"}""";

	[Fact]
	public async Task List_SendsGetAndReadsCategories()
	{
		var call = await CaptureIeAsync((c, ct) => c.Categories.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/categories");

		var categories = await ReadMappedAsync((c, ct) => c.Categories.ListAsync(ct), $"[{CategoryJson}]");
		categories.Should().ContainSingle().Which.Should().BeEquivalentTo(new Category { Id = 2, Name = "User management" });
	}

	[Fact]
	public async Task Get_SendsId()
	{
		var call = await CaptureIeAsync((c, ct) => c.Categories.GetAsync(2, ct), CategoryJson);
		call.ShouldBe(HttpMethod.Get, "/api/categories/2");

		var category = await ReadMappedAsync((c, ct) => c.Categories.GetAsync(2, ct), CategoryJson);
		category.Name.Should().Be("User management");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Categories.GetAsync(99, ct), HttpStatusCode.NotFound, "Category not found");
}
