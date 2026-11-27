# Tenable Platform & Settings: Recast Rules

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Recast Rules`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `v1/recast/rules` | `IPlatformRecastRules.CreateAsync` | `PlatformRecastRulesTests.Create_PostsRuleAndReadsIt` |
| GET | `v1/recast/rules/{rule_id}` | `IPlatformRecastRules.GetAsync` | `PlatformRecastRulesTests.GetUpdateAndDelete_AddressRule` |
| PUT | `v1/recast/rules/{rule_id}` | `IPlatformRecastRules.UpdateAsync` | `PlatformRecastRulesTests.GetUpdateAndDelete_AddressRule` |
| DELETE | `v1/recast/rules/{rule_id}` | `IPlatformRecastRules.DeleteAsync` | `PlatformRecastRulesTests.GetUpdateAndDelete_AddressRule` |
| GET | `v1/recast/rules/filters` | `IPlatformRecastRules.ListFiltersAsync` | `PlatformRecastRulesTests.ListFilters_ReadsFilters` |
| POST | `v1/recast/rules/search` | `IPlatformRecastRules.SearchAsync` | `PlatformRecastRulesTests.Search_PostsQueryAndIsAllowedWhenReadOnly` |
