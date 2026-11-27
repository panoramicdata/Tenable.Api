# Identity Exposure: Lockout Policy

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Lockout Policy`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/lockout-policy` | `IIdentityExposureLockoutPolicy.GetAsync` | `IdentityExposureLockoutPolicyTests.Get_SendsGetAndReadsPolicy` |
| PATCH | `api/lockout-policy` | `IIdentityExposureLockoutPolicy.UpdateAsync` | `IdentityExposureLockoutPolicyTests.Update_PatchesOnlyTheGivenFieldsAndIsRefusedWhenReadOnly` |
