using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public class ExposureTagsTests
{
	[Fact]
	public async Task ListProperties_ReadsProperties()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Tags.ListPropertiesAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/tags/properties");

		var properties = await TestClient.ReadAsync<TenableCloudClient, InventoryPropertyList>((c, ct) => c.ExposureManagement.Tags.ListPropertiesAsync(ct), ExposureInventoryTests.PropertiesJson);
		properties.Should().BeEquivalentTo(ExposureInventoryTests.ExpectedProperties);
	}

	[Fact]
	public async Task Search_PostsQueryAndIsAllowedWhenReadOnly()
	{
		var options = new InventorySearchOptions { Sort = "total_weakness_count:desc" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Tags.SearchAsync(options, ExposureInventoryTests.Search(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/tags/search", "?sort=total_weakness_count%3Adesc", ExposureInventoryTests.SearchJson);

		const string json = $$$"""
			{"data": [{"id": "d33ae4f1-cc87-42c0-956a-045aa73c33a6", "name": "Office", "product": "TENABLE_IO", "type": "STATIC", "asset_count": 12,
			"total_weakness_count": 15, "weakness_severity_counts": {"low": 1, "medium": 2, "high": 4, "critical": 8, "total": 15}, "extra_properties": {"owner": "it"}}],
			"pagination": {{{ExposureInventoryTests.PaginationJson}}} }
			""";
		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, TagSearchResult>((c, ct) => c.ExposureManagement.Tags.SearchAsync(null, ExposureInventoryTests.Search(), ct), json);
		result.Pagination.Should().BeEquivalentTo(ExposureInventoryTests.ExpectedPagination);
		result.Data.Should().ContainSingle().Which.Should().BeEquivalentTo(
			new ExposureTag
			{
				Id = Guid.Parse("d33ae4f1-cc87-42c0-956a-045aa73c33a6"),
				Name = "Office",
				Product = "TENABLE_IO",
				Type = "STATIC",
				AssetCount = 12,
				TotalWeaknessCount = 15,
				WeaknessSeverityCounts = new WeaknessSeverityCounts { Low = 1, Medium = 2, High = 4, Critical = 8, Total = 15 }
			},
			o => o.Excluding(t => t.ExtraProperties));
		result.Data[0].ExtraProperties!.Value.GetProperty("owner").GetString().Should().Be("it");
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.Tags.ListPropertiesAsync(ct),
			HttpStatusCode.Unauthorized,
			"""{"message": "Invalid Credentials"}""",
			"Invalid Credentials");
}
