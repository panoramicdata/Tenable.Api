# Vulnerability Management: Exposure Response Combinations

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exposure Response Combinations`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/combinations/timeline` | `IVmExposureResponseCombinations.ListTimelineAsync` | `VmExposureResponseCombinationsTests.ListTimeline_GetsEventsAndMapsEveryField` |
| GET | `exposure-response/combinations` | `IVmExposureResponseCombinations.ListAsync` | `VmExposureResponseCombinationsTests.List_SendsTypeAndMapsEveryField` |
| POST | `exposure-response/combinations` | `IVmExposureResponseCombinations.CreateAsync` | `VmExposureResponseCombinationsTests.Create_PostsQueryAndReadsId` |
| GET | `exposure-response/combinations/{combination_id}` | `IVmExposureResponseCombinations.GetAsync` | `VmExposureResponseCombinationsTests.Get_GetsCombinationAndMapsEveryField` |
| PUT | `exposure-response/combinations/{combination_id}` | `IVmExposureResponseCombinations.UpdateAsync` | `VmExposureResponseCombinationsTests.Update_PutsQuery` |
| DELETE | `exposure-response/combinations/{combination_id}` | `IVmExposureResponseCombinations.DeleteAsync` | `VmExposureResponseCombinationsTests.Delete_DeletesCombination` |
