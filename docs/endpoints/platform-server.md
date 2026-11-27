# Tenable Platform & Settings: Server

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Server`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `server/properties` | `IPlatformServer.GetPropertiesAsync` | `PlatformServerTests.GetProperties_GetsAndReadsEveryField` |
| GET | `server/status` | `IPlatformServer.GetStatusAsync` | `PlatformServerTests.GetStatus_GetsAndReadsStatus` |
