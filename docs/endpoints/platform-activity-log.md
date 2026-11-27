# Tenable Platform & Settings: Activity Log

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Activity Log`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `audit-log/v1/events` | `IPlatformActivityLog.ListAsync` | `PlatformActivityLogTests.List_SendsRepeatedFiltersAndOptions` |
