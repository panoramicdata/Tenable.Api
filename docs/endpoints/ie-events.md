# Identity Exposure: Events

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Events`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/directories/{directoryId}/events/{id}` | `IIdentityExposureEvents.GetAsync` | `IdentityExposureEventsTests.Get_SendsDirectoryAndIdAndReadsEvent` |
| POST | `api/events/search` | `IIdentityExposureEvents.SearchAsync` | `IdentityExposureEventsTests.Search_PostsFiltersAndIsAllowedWhenReadOnly` |
| GET | `api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{id}` | `IIdentityExposureEvents.GetByInfrastructureAsync` | `IdentityExposureEventsTests.GetByInfrastructure_SendsPath` |
