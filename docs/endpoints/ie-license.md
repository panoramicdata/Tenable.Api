# Identity Exposure: License

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `License`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/license` | `IIdentityExposureLicense.GetAsync` | `IdentityExposureLicenseTests.Get_SendsGetAndReadsLicense` |
| POST | `api/license` | `IIdentityExposureLicense.UploadAsync` | `IdentityExposureLicenseTests.Upload_PostsLicenseAndIsRefusedWhenReadOnly` |
| GET | `api/license/product-association` | `IIdentityExposureLicense.GetProductAssociationAsync` | `IdentityExposureLicenseTests.GetProductAssociation_SendsGetAndReadsAssociation` |
