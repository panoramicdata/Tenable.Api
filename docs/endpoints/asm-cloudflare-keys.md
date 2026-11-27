# Attack Surface Management: Cloudflare Keys

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Cloudflare Keys`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `business/cloudflare-keys` | `IAsmCloudflareKeys.ListAsync` | `AsmCloudflareKeysTests.List_ReadsKeys` |
| POST | `business/cloudflare-keys` | `IAsmCloudflareKeys.CreateAsync` | `AsmCloudflareKeysTests.Create_PostsApiKey` |
| POST | `business/cloudflare-keys/{id}` | `IAsmCloudflareKeys.UpdateAsync` | `AsmCloudflareKeysTests.Update_PostsName` |
| DELETE | `business/cloudflare-keys/{id}` | `IAsmCloudflareKeys.DeleteAsync` | `AsmCloudflareKeysTests.Delete_SendsDelete` |
| GET | `business/cloudflare-keys/{id}/zones` | `IAsmCloudflareKeys.ListZonesAsync` | `AsmCloudflareKeysTests.ListZones_ReadsZones` |
