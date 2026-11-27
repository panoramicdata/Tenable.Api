# Tenable Platform & Settings: Access Control (API)

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Access Control (API)`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `access-control/v1/api-security-settings` | `IPlatformApiSecurity.GetAsync` | `PlatformApiSecurityTests.Get_GetsAndReadsSettings` |
| PUT | `access-control/v1/api-security-settings` | `IPlatformApiSecurity.UpdateAsync` | `PlatformApiSecurityTests.Update_PutsSettings` |
