# Identity Exposure: Attack Type Options

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attack Type Options`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options` | `IIdentityExposureAttackTypeOptions.ListAsync` | `IdentityExposureAttackTypeOptionsTests.List_SendsStageAndReadsOptions` |
| POST | `api/profiles/{profileId}/attack-types/{attackTypeId}/attack-type-options` | `IIdentityExposureAttackTypeOptions.CreateAsync` | `IdentityExposureAttackTypeOptionsTests.Create_PostsOptionsAndIsRefusedWhenReadOnly` |
