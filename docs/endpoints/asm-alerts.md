# Attack Surface Management: Alerts

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Alerts`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `alerts` | `IAsmAlerts.ListAsync` | `AsmAlertsTests.List_SendsOptionsAndReadsAlerts` |
