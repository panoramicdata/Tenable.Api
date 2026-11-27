# Identity Exposure: Widgets

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Widgets`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/dashboards/{dashboardId}/widgets` | `IIdentityExposureWidgets.ListAsync` | `IdentityExposureWidgetsTests.List_SendsGetAndReadsWidgets` |
| POST | `api/dashboards/{dashboardId}/widgets` | `IIdentityExposureWidgets.CreateAsync` | `IdentityExposureWidgetsTests.Create_PostsPositionSizeAndTitle` |
| GET | `api/dashboards/{dashboardId}/widgets/{id}` | `IIdentityExposureWidgets.GetAsync` | `IdentityExposureWidgetsTests.Get_SendsIdsAndReadsWidget` |
| PATCH | `api/dashboards/{dashboardId}/widgets/{id}` | `IIdentityExposureWidgets.UpdateAsync` | `IdentityExposureWidgetsTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/dashboards/{dashboardId}/widgets/{id}` | `IIdentityExposureWidgets.DeleteAsync` | `IdentityExposureWidgetsTests.Delete_SendsDelete` |
| GET | `api/dashboards/{dashboardId}/widgets/{id}/options` | `IIdentityExposureWidgets.GetOptionsAsync` | `IdentityExposureWidgetsTests.GetOptions_SendsGetAndReadsSeries` |
| PUT | `api/dashboards/{dashboardId}/widgets/{id}/options` | `IIdentityExposureWidgets.SetOptionsAsync` | `IdentityExposureWidgetsTests.SetOptions_PutsSeries` |
