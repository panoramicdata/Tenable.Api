# Identity Exposure: Attack Type Configuration

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Attack Type Configuration`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/attack-type-configuration` | `IIdentityExposureAttackTypeConfiguration.GetAsync` | `IdentityExposureAttackTypeConfigurationTests.Get_SendsGetAndReadsConfiguration` |
| PATCH | `api/attack-type-configuration` | `IIdentityExposureAttackTypeConfiguration.UpdateAsync` | `IdentityExposureAttackTypeConfigurationTests.Update_PatchesPairs` |
