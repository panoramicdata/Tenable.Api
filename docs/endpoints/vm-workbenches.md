# Vulnerability Management: Workbenches

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Workbenches`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `workbenches/assets` | `IVmWorkbenches.ListAssetsAsync` | `VmWorkbenchesTests.ListAssets_SendsAllFieldsAndMapsEveryField` |
| GET | `workbenches/assets/{asset_id}/info` | `IVmWorkbenches.GetAssetInfoAsync` | `VmWorkbenchesTests.GetAssetInfo_GetsAssetAndMapsEveryField` |
| GET | `workbenches/assets/{asset_id}/vulnerabilities` | `IVmWorkbenches.ListAssetVulnerabilitiesAsync` | `VmWorkbenchesTests.ListAssetVulnerabilities_GetsAssetVulnerabilities` |
| GET | `workbenches/assets/{asset_id}/vulnerabilities/{plugin_id}/info` | `IVmWorkbenches.GetAssetVulnerabilityInfoAsync` | `VmWorkbenchesTests.GetAssetVulnerabilityInfo_GetsAssetPlugin` |
| GET | `workbenches/assets/{asset_id}/vulnerabilities/{plugin_id}/outputs` | `IVmWorkbenches.ListAssetVulnerabilityOutputsAsync` | `VmWorkbenchesTests.ListAssetVulnerabilityOutputs_GetsAssetPluginOutputs` |
| DELETE | `workbenches/assets/{asset_uuid} (deprecated)` | | |
| GET | `workbenches/assets/{asset_uuid}/activity` | `IVmWorkbenches.GetAssetActivityAsync` | `VmWorkbenchesTests.GetAssetActivity_GetsActivityAndMapsEveryField` |
| GET | `workbenches/assets/vulnerabilities` | `IVmWorkbenches.ListAssetVulnerabilityCountsAsync` | `VmWorkbenchesTests.ListAssetVulnerabilityCounts_GetsCountsAndMapsEveryField` |
| GET | `workbenches/export (deprecated)` | | |
| GET | `workbenches/export/{file_id}/download (deprecated)` | | |
| GET | `workbenches/export/{file_id}/status (deprecated)` | | |
| GET | `workbenches/vulnerabilities` | `IVmWorkbenches.ListVulnerabilitiesAsync` | `VmWorkbenchesTests.ListVulnerabilities_SendsIndexedFiltersAndMapsEveryField` |
| GET | `workbenches/vulnerabilities/{plugin_id}/info` | `IVmWorkbenches.GetVulnerabilityInfoAsync` | `VmWorkbenchesTests.GetVulnerabilityInfo_GetsPluginAndMapsEveryField` |
| GET | `workbenches/vulnerabilities/{plugin_id}/outputs` | `IVmWorkbenches.ListVulnerabilityOutputsAsync` | `VmWorkbenchesTests.ListVulnerabilityOutputs_GetsOutputsAndMapsEveryField` |
