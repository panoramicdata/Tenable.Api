# Exposure Management: Connectors

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Connectors`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/t1/connectors/logs` | `IExposureConnectors.ListLogsAsync` | `ExposureConnectorsTests.ListLogs_SendsFiltersAndReadsLogs` |
