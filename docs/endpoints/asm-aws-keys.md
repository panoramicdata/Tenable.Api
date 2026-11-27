# Attack Surface Management: Aws Keys

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Aws Keys`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `business/aws-keys` | `IAsmAwsKeys.ListAsync` | `AsmAwsKeysTests.List_ReadsKeys` |
| POST | `business/aws-keys` | `IAsmAwsKeys.CreateAsync` | `AsmAwsKeysTests.Create_PostsAccessKeys` |
| POST | `business/aws-keys/{id}` | `IAsmAwsKeys.UpdateAsync` | `AsmAwsKeysTests.Update_PostsName` |
| DELETE | `business/aws-keys/{id}` | `IAsmAwsKeys.DeleteAsync` | `AsmAwsKeysTests.Delete_SendsDelete` |
| POST | `business/aws-keys/keyless` | `IAsmAwsKeys.CreateKeylessAsync` | `AsmAwsKeysTests.CreateKeyless_PostsRole` |
