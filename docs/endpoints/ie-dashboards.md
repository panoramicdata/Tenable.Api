# Identity Exposure: Dashboards

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Dashboards`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/dashboards` | `IIdentityExposureDashboards.ListAsync` | `IdentityExposureDashboardsTests.List_SendsGetAndReadsDashboards` |
| POST | `api/dashboards` | `IIdentityExposureDashboards.CreateAsync` | `IdentityExposureDashboardsTests.Create_PostsNameAndOrder` |
| GET | `api/dashboards/{id}` | `IIdentityExposureDashboards.GetAsync` | `IdentityExposureDashboardsTests.Get_SendsIdAndReadsDashboard` |
| PATCH | `api/dashboards/{id}` | `IIdentityExposureDashboards.UpdateAsync` | `IdentityExposureDashboardsTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/dashboards/{id}` | `IIdentityExposureDashboards.DeleteAsync` | `IdentityExposureDashboardsTests.Delete_SendsDelete` |
