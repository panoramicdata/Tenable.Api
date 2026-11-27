# Web App Scanning: Plugins

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Plugins`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/plugins` | `IWasPlugins.ListAsync` | `WasPluginsTests.List_SendsPagingAndReadsPlugins` |
| GET | `was/v2/plugins/{plugin_id}` | `IWasPlugins.GetAsync` | `WasPluginsTests.Get_ReadsEveryField` |
