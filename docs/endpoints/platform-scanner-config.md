# Tenable Platform & Settings: Scanner Config

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Scanner Config`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/config` | `IPlatformScannerConfig.GetAsync` | `PlatformScannerConfigTests.Get_ReadsConfiguration` |
| PUT | `scanners/config` | `IPlatformScannerConfig.UpdateAsync` | `PlatformScannerConfigTests.Update_PutsConfiguration` |
