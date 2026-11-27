# Identity Exposure: Categories

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Categories`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/categories` | `IIdentityExposureCategories.ListAsync` | `IdentityExposureCategoriesTests.List_SendsGetAndReadsCategories` |
| GET | `api/categories/{id}` | `IIdentityExposureCategories.GetAsync` | `IdentityExposureCategoriesTests.Get_SendsId` |
