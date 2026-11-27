# Identity Exposure: SAML Configuration

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `SAML Configuration`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/saml-configuration` | `IIdentityExposureSamlConfiguration.GetAsync` | `IdentityExposureSamlConfigurationTests.Get_SendsGetAndReadsSettings` |
| PATCH | `api/saml-configuration` | `IIdentityExposureSamlConfiguration.UpdateAsync` | `IdentityExposureSamlConfigurationTests.Update_PatchesSettingsAndIsRefusedWhenReadOnly` |
| GET | `api/saml-configuration/generate-certificate` | `IIdentityExposureSamlConfiguration.GenerateCertificateAsync` | `IdentityExposureSamlConfigurationTests.GenerateCertificate_SendsGetAndReadsCertificate` |
