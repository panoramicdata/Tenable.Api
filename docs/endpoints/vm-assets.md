# Vulnerability Management: Assets

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Assets`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `api/v2/assets/bulk-jobs/acr` | `IVmAssets.UpdateAcrAsync` | `VmAssetsTests.UpdateAcr_PostsRatings` |
| POST | `api/v2/assets/bulk-jobs/delete` | `IVmAssets.DeleteAsync` | `VmAssetsTests.Delete_PostsQuery` |
| POST | `api/v2/assets/bulk-jobs/move-to-network` | `IVmAssets.MoveToNetworkAsync` | `VmAssetsTests.MoveToNetwork_PostsNetworksAndMapsEveryField` |
| GET | `assets` | `IVmAssets.ListAsync` | `VmAssetsTests.List_GetsAssetsAndMapsEveryField` |
| GET | `assets/{asset_uuid}` | `IVmAssets.GetAsync` | `VmAssetsTests.Get_GetsAssetAndMapsEveryField` |
| GET | `import/asset-jobs` | `IVmAssets.ListImportJobsAsync` | `VmAssetsTests.ListImportJobs_GetsJobsAndMapsEveryField` |
| GET | `import/asset-jobs/{asset_import_job_uuid}` | `IVmAssets.GetImportJobAsync` | `VmAssetsTests.GetImportJob_GetsJobAndMapsEveryField` |
| POST | `import/assets` | `IVmAssets.ImportAsync` | `VmAssetsTests.Import_PostsAssetsAndReadsJob` |
