# Identity Exposure: Preferences

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Preferences`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/preferences` | `IIdentityExposurePreferences.GetAsync` | `IdentityExposurePreferencesTests.Get_SendsGetAndReadsPreferences` |
| PATCH | `api/preferences` | `IIdentityExposurePreferences.UpdateAsync` | `IdentityExposurePreferencesTests.Update_PatchesLanguageAndIsRefusedWhenReadOnly` |
