# Exposure Management: Exposure View

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Exposure View`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/t1/exposure-view/cards` | `IExposureView.ListCardsAsync` | `ExposureViewTests.ListCards_SendsOptionsAndReadsCards` |
| GET | `api/v1/t1/exposure-view/cards/{card_id}` | `IExposureView.GetCardAsync` | `ExposureViewTests.GetCard_SendsOptionsAndReadsEveryField` |
