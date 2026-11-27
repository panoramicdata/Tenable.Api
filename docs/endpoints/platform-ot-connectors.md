# Tenable Platform & Settings: OT Connectors

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `OT Connectors`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `sensors` | `IPlatformOtConnectors.CreateAsync` | `PlatformOtConnectorsTests.Create_SendsLinkingHeadersAndBody` |
| GET | `sensors/{type}` | `IPlatformOtConnectors.ListAsync` | `PlatformOtConnectorsTests.List_SendsOptionsAndReadsPage` |
| GET | `sensors/{type}/{id}` | `IPlatformOtConnectors.GetAsync` | `PlatformOtConnectorsTests.Get_ReadsConnector` |
| PUT | `sensors/{type}/{id}` | `IPlatformOtConnectors.UpdateAsync` | `PlatformOtConnectorsTests.UpdateAndDelete_AddressConnector` |
| DELETE | `sensors/{type}/{id}` | `IPlatformOtConnectors.DeleteAsync` | `PlatformOtConnectorsTests.UpdateAndDelete_AddressConnector` |
| POST | `sensors/{type}/linking-key` | `IPlatformOtConnectors.CreateLinkingKeyAsync` | `PlatformOtConnectorsTests.CreateLinkingKey_ReadsKey` |
