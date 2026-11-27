# Attack Surface Management: Azure Keys

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Azure Keys`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `business/azure-keys` | `IAsmAzureKeys.ListAsync` | `AsmAzureKeysTests.List_ReadsKeys` |
| POST | `business/azure-keys` | `IAsmAzureKeys.CreateAsync` | `AsmAzureKeysTests.Create_PostsSecret` |
| POST | `business/azure-keys/{id}` | `IAsmAzureKeys.UpdateAsync` | `AsmAzureKeysTests.Update_PostsName` |
| DELETE | `business/azure-keys/{id}` | `IAsmAzureKeys.DeleteAsync` | `AsmAzureKeysTests.Delete_SendsDelete` |
| GET | `business/azure-keys/identity-id` | `IAsmAzureKeys.GetIdentityAsync` | `AsmAzureKeysTests.GetIdentity_ReadsIdentity` |
| POST | `business/azure-keys/keyless` | `IAsmAzureKeys.CreateKeylessAsync` | `AsmAzureKeysTests.CreateKeyless_PostsTenantAndClient` |
