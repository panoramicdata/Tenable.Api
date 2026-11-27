# Exposure Management: Attack Path

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attack Path`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `api/v1/t1/apa/top-attack-paths/search` | `IExposureAttackPaths.SearchPathsAsync` | `ExposureAttackPathsTests.SearchPaths_SendsOptionsAndNestedFilter`, `ExposureAttackPathsTests.SearchPaths_WithEmptyFilter_SendsEmptyObjectAndIsAllowedWhenReadOnly` |
| POST | `api/v1/t1/apa/top-attack-techniques/search` | `IExposureAttackPaths.SearchTechniquesAsync` | `ExposureAttackPathsTests.SearchTechniques_SendsOptionsAndReadsTechniques` |
