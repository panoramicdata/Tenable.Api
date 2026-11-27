# Identity Exposure: LDAP Configuration

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `LDAP Configuration`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/ldap-configuration` | `IIdentityExposureLdapConfiguration.GetAsync` | `IdentityExposureLdapConfigurationTests.Get_SendsGetAndReadsSettings` |
| PATCH | `api/ldap-configuration` | `IIdentityExposureLdapConfiguration.UpdateAsync` | `IdentityExposureLdapConfigurationTests.Update_PatchesSettingsAndIsRefusedWhenReadOnly` |
