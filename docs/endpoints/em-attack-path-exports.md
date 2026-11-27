# Exposure Management: Attack Path Exports

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attack Path Exports`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/export/{export_id}/download` | `IExposureAttackPathExports.DownloadAsync` | `ExposureAttackPathExportsTests.Download_ReturnsTheFile` |
| GET | `api/v1/export/{export_id}/status` | `IExposureAttackPathExports.GetStatusAsync` | `ExposureAttackPathExportsTests.GetStatus_ReadsStatus` |
| POST | `api/v1/export/attack-path` | `IExposureAttackPathExports.ExportPathsAsync` | `ExposureAttackPathExportsTests.ExportPaths_PostsEveryFieldAndIsAllowedWhenReadOnly` |
| POST | `api/v1/export/attack-technique` | `IExposureAttackPathExports.ExportTechniquesAsync` | `ExposureAttackPathExportsTests.ExportTechniques_PostsEveryFieldAndIsAllowedWhenReadOnly` |
| POST | `api/v1/export/mitre-heatmap` | `IExposureAttackPathExports.ExportMitreHeatmapAsync` | `ExposureAttackPathExportsTests.ExportMitreHeatmap_PostsEveryFieldAndIsAllowedWhenReadOnly` |
