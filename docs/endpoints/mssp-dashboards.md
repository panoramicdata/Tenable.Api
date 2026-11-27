# MSSP: Dashboards

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Dashboards`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/dashboard` | `IMsspPortal.GetDashboardWidgetAsync` | `MsspPortalTests.GetDashboardWidget_SendsWidgetAndReadsLicensingData`, `MsspPortalTests.GetDashboardWidget_ReadsScanResults` |
