# Identity Exposure: Application Settings

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Application Settings`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/application-settings` | `IIdentityExposureApplicationSettings.GetAsync` | `IdentityExposureApplicationSettingsTests.Get_SendsGetAndReadsEverySetting` |
| PATCH | `api/application-settings` | `IIdentityExposureApplicationSettings.UpdateAsync` | `IdentityExposureApplicationSettingsTests.Update_PatchesOnlyTheGivenSettings` |
