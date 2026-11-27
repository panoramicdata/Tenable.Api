# Identity Exposure: Alerts

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Alerts`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/alerts/{id}` | `IIdentityExposureAlerts.GetAsync` | `IdentityExposureAlertsTests.Get_SendsId` |
| PATCH | `api/alerts/{id}` | `IIdentityExposureAlerts.UpdateAsync` | `IdentityExposureAlertsTests.Update_PatchesAlertAndReadsIt` |
| GET | `api/profiles/{profileId}/alerts` | `IIdentityExposureAlerts.ListAsync` | `IdentityExposureAlertsTests.List_SendsFiltersAndPagingAndReadsAlerts` |
| PATCH | `api/profiles/{profileId}/alerts` | `IIdentityExposureAlerts.UpdateAllAsync` | `IdentityExposureAlertsTests.UpdateAll_PatchesProfileAlerts` |
