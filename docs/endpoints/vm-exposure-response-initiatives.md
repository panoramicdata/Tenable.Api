# Vulnerability Management: Exposure Response Initiatives

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exposure Response Initiatives`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v3/initiatives/{initiative_id}/filter` | `IVmExposureResponseInitiatives.GetFilterAsync` | `VmExposureResponseInitiativesTests.GetFilter_GetsFilterAndMapsEveryField` |
| POST | `api/v3/initiatives/{initiative_id}/share/{user_id}` | `IVmExposureResponseInitiatives.ShareAsync` | `VmExposureResponseInitiativesTests.Share_PostsCombinationsAndReadsId` |
| GET | `exposure-response/initiatives` | `IVmExposureResponseInitiatives.ListAsync` | `VmExposureResponseInitiativesTests.List_GetsInitiativesAndMapsEveryField` |
| POST | `exposure-response/initiatives` | `IVmExposureResponseInitiatives.CreateAsync` | `VmExposureResponseInitiativesTests.Create_PostsInitiativeAndReadsId` |
| GET | `exposure-response/initiatives/{initiative_id}` | `IVmExposureResponseInitiatives.GetAsync` | `VmExposureResponseInitiativesTests.Get_GetsInitiativeAndMapsEveryField` |
| PUT | `exposure-response/initiatives/{initiative_id}` | `IVmExposureResponseInitiatives.UpdateAsync` | `VmExposureResponseInitiativesTests.Update_PutsInitiative` |
| DELETE | `exposure-response/initiatives/{initiative_id}` | `IVmExposureResponseInitiatives.DeleteAsync` | `VmExposureResponseInitiativesTests.Delete_DeletesInitiative` |
