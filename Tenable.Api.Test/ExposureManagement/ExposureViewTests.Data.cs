using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.Test.ExposureManagement;

internal static class ExposureViewTestsData
{
	internal const string CardId = "2ea46426-7ca3-4fe6-85c3-c16eb2ccd94b";

	internal static DateTimeOffset Day(int dayOfMonth) => new(2026, 6, dayOfMonth, 0, 0, 0, TimeSpan.Zero);

	internal const string TagJson = """
		{"id": "t1", "name": "Office", "origin": "TENABLE_IO", "category_id": "c1", "category_name": "Location", "dynamic": true, "asset_count": 12,
		"avg_ces_score": 300, "asset_query": {"mode": "simple", "text_query": "office"}}
		""";

	internal static readonly string CardJson = $$$"""
		{"id": "2ea46426-7ca3-4fe6-85c3-c16eb2ccd94b", "name": "supercustom", "card_type": "CUSTOM", "is_global_card": false, "tag_count": 3,
		"created_at": "2026-05-02T20:25:05Z", "updated_at": "2026-06-10T15:35:17Z", "last_data_update_date": "2026-06-28T22:32:11Z",
		"sources": ["NESSUS"], "exposures": ["WAS", "VM"], "ces_trend": [{"date": "2026-06-21T00:00:00Z", "ces_score": 0}],
		"ces_scores": {
			"per_exposure": [{"exposure_class": "VM", "ces_score": {"score": 124, "grade": "A"}}],
			"per_tag": [{"tag": {{{TagJson}}}, "ces_score": {"score": 300, "grade": "B"}}],
			"total": {"score": 0, "grade": "A"}},
		"exposure_classes_details": {"VM": {
			"score_benchmark": {"industry_benchmark": {"industry_id": 7, "ces_score": {"score": 500, "grade": "C"}}, "population_benchmark": {"score": 600, "grade": "D"}},
			"asset_risk_breakdown": {"critical": 10.5, "high": 20.5, "medium_low": 69},
			"score_trend_metric": {"ces_trend": [{"date": "2026-06-01T00:00:00Z", "ces_score": {"score": 124, "grade": "A"}}], "target_score": 1000,
				"events": [{"timestamp": "2026-06-02T00:00:00Z", "description": "Plugin update", "executive_summary": "Score improved",
					"event_detail": [{"affected_points": -124, "risk_categories": ["Vulnerability"], "exposure_classes": ["VM"],
						"description": {"rank": 1, "change_title": "Remediated", "change_label": "Fixed", "value_before": "124", "value_after": "0"}}]}]},
			"sla_efficiency": [{"sla_severity_level": "MEDIUM", "sla_inside_count": 1, "sla_total_count": 234, "sla_efficiency": 0.4, "sla_efficiency_target": 54}],
			"sla_breakdown": {
				"risk_distribution": {
					"risks_inside_sla": {"number_of_risks": 5, "percentage_of_total": 25, "business_context": {
						"top_affecting_tags": [{"id": "t2", "name": "Servers"}],
						"category_distribution": [{"data_category": "VULNERABILITY", "contribution_percentage": 60}],
						"exposure_class_distribution": [{"exposure_class": "VM", "contribution_percentage": 100}]}},
					"risks_outside_sla": {"number_of_risks": 15, "percentage_of_total": 75}},
				"risk_distribution_in_days": {"inside_sla": 30, "outside_sla": 90},
				"exposure_category_breakdown": [{"exposure_class": "WAS", "contribution_percentage": 40}],
				"top_affecting_tags": [{"id": "t3", "name": "Web"}]} } } }
		""";

	internal static ExposureCard ExpectedCard() => new()
	{
		Id = CardId,
		Name = "supercustom",
		CardType = "CUSTOM",
		IsGlobalCard = false,
		TagCount = 3,
		CreatedAt = new DateTimeOffset(2026, 5, 2, 20, 25, 5, TimeSpan.Zero),
		UpdatedAt = new DateTimeOffset(2026, 6, 10, 15, 35, 17, TimeSpan.Zero),
		LastDataUpdateDate = new DateTimeOffset(2026, 6, 28, 22, 32, 11, TimeSpan.Zero),
		Sources = ["NESSUS"],
		Exposures = ["WAS", "VM"],
		CesTrend = [new CesTrendPoint { Date = Day(21), CesScore = 0 }],
		CesScores = new ExposureCardScores
		{
			PerExposure = [new ExposureClassScore { ExposureClass = "VM", CesScore = new CesScore { Score = 124, Grade = "A" } }],
			PerTag =
			[
				new ExposureTagScore
				{
					Tag = new ExposureCardTag { Id = "t1", Name = "Office", Origin = "TENABLE_IO", CategoryId = "c1", CategoryName = "Location", Dynamic = true, AssetCount = 12, AverageCesScore = 300 },
					CesScore = new CesScore { Score = 300, Grade = "B" }
				}
			],
			Total = new CesScore { Score = 0, Grade = "A" }
		},
		ExposureClassesDetails = new Dictionary<string, ExposureClassDetails> { ["VM"] = ExpectedVmDetails() }
	};

	internal static ExposureClassDetails ExpectedVmDetails() => new()
	{
		ScoreBenchmark = new ScoreBenchmark
		{
			IndustryBenchmark = new IndustryBenchmark { IndustryId = 7, CesScore = new CesScore { Score = 500, Grade = "C" } },
			PopulationBenchmark = new CesScore { Score = 600, Grade = "D" }
		},
		AssetRiskBreakdown = new AssetRiskBreakdown { Critical = 10.5, High = 20.5, MediumLow = 69 },
		ScoreTrendMetric = new ScoreTrendMetric
		{
			CesTrend = [new CesGradeTrendPoint { Date = Day(1), CesScore = new CesScore { Score = 124, Grade = "A" } }],
			TargetScore = 1000,
			Events =
			[
				new ScoreEvent
				{
					Timestamp = Day(2),
					Description = "Plugin update",
					ExecutiveSummary = "Score improved",
					Details =
					[
						new ScoreEventDetail
						{
							AffectedPoints = -124,
							RiskCategories = ["Vulnerability"],
							ExposureClasses = ["VM"],
							Description = new ScoreEventChange { Rank = 1, ChangeTitle = "Remediated", ChangeLabel = "Fixed", ValueBefore = "124", ValueAfter = "0" }
						}
					]
				}
			]
		},
		SlaEfficiency = [new SlaEfficiency { SeverityLevel = "MEDIUM", InsideCount = 1, TotalCount = 234, Efficiency = 0.4, EfficiencyTarget = 54 }],
		SlaBreakdown = ExpectedSlaBreakdown()
	};

	internal static SlaBreakdown ExpectedSlaBreakdown() => new()
	{
		RiskDistribution = new SlaRiskDistribution
		{
			RisksInsideSla = new SlaRiskGroup
			{
				NumberOfRisks = 5,
				PercentageOfTotal = 25,
				BusinessContext = new SlaBusinessContext
				{
					TopAffectingTags = [new ExposureCardTag { Id = "t2", Name = "Servers" }],
					CategoryDistribution = [new DataCategoryContribution { DataCategory = "VULNERABILITY", ContributionPercentage = 60 }],
					ExposureClassDistribution = [new ExposureClassContribution { ExposureClass = "VM", ContributionPercentage = 100 }]
				}
			},
			RisksOutsideSla = new SlaRiskGroup { NumberOfRisks = 15, PercentageOfTotal = 75 }
		},
		RiskDistributionInDays = new SlaDaysDistribution { InsideSla = 30, OutsideSla = 90 },
		ExposureCategoryBreakdown = [new ExposureClassContribution { ExposureClass = "WAS", ContributionPercentage = 40 }],
		TopAffectingTags = [new ExposureCardTag { Id = "t3", Name = "Web" }]
	};
}
