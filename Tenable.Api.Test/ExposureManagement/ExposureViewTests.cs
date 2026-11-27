using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public partial class ExposureViewTests
{
	private const string CardPath = "/api/v1/t1/exposure-view/cards/2ea46426-7ca3-4fe6-85c3-c16eb2ccd94b";

	private const string CardId = "2ea46426-7ca3-4fe6-85c3-c16eb2ccd94b";

	[Fact]
	public async Task ListCards_SendsOptionsAndReadsCards()
	{
		var options = new ExposureCardListOptions { IsGlobalCard = false, TextQuery = "custom", SortingOrder = "desc", Limit = 25, Offset = 25 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.ExposureView.ListCardsAsync(options, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/exposure-view/cards", "?is_global_card=false&text_query=custom&sorting_order=desc&limit=25&offset=25");

		const string json = """
			{"data": [{"id": "12345", "name": "Example Card", "card_type": "GLOBAL", "is_global_card": true, "tag_count": 2,
			"created_at": "2026-05-02T20:25:05Z", "updated_at": "2026-06-10T15:35:17Z", "ces_score": {"score": 450, "grade": "C"}, "sla_percentage": 87.5,
			"ces_trend": [{"date": "2026-06-21T00:00:00Z", "ces_score": 440}], "exposure_class": ["VM", "WAS"], "last_data_update_date": "2026-06-28T22:32:11Z",
			"sources": ["NESSUS"]}],
			"pagination": {"offset": 0, "limit": 25, "total_record_count": 1}}
			""";
		var list = await TestClient.ReadAsync<TenableCloudClient, ExposureCardList>((c, ct) => c.ExposureManagement.ExposureView.ListCardsAsync(null, ct), json);
		list.Should().BeEquivalentTo(new ExposureCardList
		{
			Pagination = new ExposureCardPagination { Offset = 0, Limit = 25, TotalRecordCount = 1 },
			Data =
			[
				new ExposureCardSummary
				{
					Id = "12345",
					Name = "Example Card",
					CardType = "GLOBAL",
					IsGlobalCard = true,
					TagCount = 2,
					CreatedAt = new DateTimeOffset(2026, 5, 2, 20, 25, 5, TimeSpan.Zero),
					UpdatedAt = new DateTimeOffset(2026, 6, 10, 15, 35, 17, TimeSpan.Zero),
					CesScore = new CesScore { Score = 450, Grade = "C" },
					SlaPercentage = 87.5,
					CesTrend = [new CesTrendPoint { Date = Day(21), CesScore = 440 }],
					ExposureClasses = ["VM", "WAS"],
					LastDataUpdateDate = new DateTimeOffset(2026, 6, 28, 22, 32, 11, TimeSpan.Zero),
					Sources = ["NESSUS"]
				}
			]
		});
	}

	[Fact]
	public async Task GetCard_SendsOptionsAndReadsEveryField()
	{
		var options = new ExposureCardOptions
		{
			TrendStartDate = Day(1),
			TrendEndDate = Day(28),
			SlaEfficiencyStartDate = Day(2),
			SlaEfficiencyEndDate = Day(27),
			SlaBreakdownFilter = "REMEDIATED",
			IncludeTrendEvents = true
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.ExposureView.GetCardAsync(CardId, options, ct), "{}");
		call.ShouldBe(
			HttpMethod.Get,
			CardPath,
			"?trend_start_date=2026-06-01T00%3A00%3A00Z&trend_end_date=2026-06-28T00%3A00%3A00Z&sla_efficiency_start_date=2026-06-02T00%3A00%3A00Z"
				+ "&sla_efficiency_end_date=2026-06-27T00%3A00%3A00Z&sla_breakdown_filter=REMEDIATED&include_trend_events=true");

		var card = await TestClient.ReadAsync<TenableCloudClient, ExposureCard>((c, ct) => c.ExposureManagement.ExposureView.GetCardAsync(CardId, null, ct), CardJson);
		card.Should().BeEquivalentTo(ExpectedCard(), o => o.Excluding(c => c.CesScores!.PerTag[0].Tag!.AssetQuery));
		card.CesScores!.PerTag[0].Tag!.AssetQuery!.Value.GetProperty("mode").GetString().Should().Be("simple");
	}

	[Fact]
	public async Task GetCard_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.ExposureView.GetCardAsync("a b", null, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/exposure-view/cards/a%20b");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.ExposureView.GetCardAsync(CardId, null, ct),
			HttpStatusCode.NotFound,
			"""{"message": "Card not found"}""",
			"Card not found");

	private static DateTimeOffset Day(int day) => new(2026, 6, day, 0, 0, 0, TimeSpan.Zero);
}
