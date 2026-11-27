# Exposure Management: Tags

Client: `TenableCloudClient.ExposureManagement`. Source: the `exposure-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Tags`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/v1/t1/tags/properties` | `IExposureTags.ListPropertiesAsync` | `ExposureTagsTests.ListProperties_ReadsProperties` |
| POST | `api/v1/t1/tags/search` | `IExposureTags.SearchAsync` | `ExposureTagsTests.Search_PostsQueryAndIsAllowedWhenReadOnly` |
